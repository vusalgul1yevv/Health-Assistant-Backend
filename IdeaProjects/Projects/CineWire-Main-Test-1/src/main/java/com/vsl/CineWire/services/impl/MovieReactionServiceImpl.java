package com.vsl.CineWire.services.impl;

import com.vsl.CineWire.entities.Movie;
import com.vsl.CineWire.entities.MovieReaction;
import com.vsl.CineWire.entities.User;
import com.vsl.CineWire.entities.enums.ReactionType;
import com.vsl.CineWire.repositories.MovieReactionRepository;
import com.vsl.CineWire.repositories.MovieRepository;
import com.vsl.CineWire.repositories.UserRepository;
import com.vsl.CineWire.services.MovieReactionService;
import jakarta.persistence.EntityNotFoundException;
import lombok.RequiredArgsConstructor;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.data.redis.core.RedisTemplate;
import org.springframework.stereotype.Service;
import org.springframework.transaction.support.TransactionSynchronization;
import org.springframework.transaction.support.TransactionSynchronizationManager;
import org.springframework.transaction.annotation.Transactional;

import java.util.Optional;
import java.util.concurrent.TimeUnit;

@Service
@RequiredArgsConstructor
public class MovieReactionServiceImpl implements MovieReactionService {

    private static final Logger log = LoggerFactory.getLogger(MovieReactionServiceImpl.class);

    private final MovieReactionRepository reactionRepository;
    private final MovieRepository movieRepository;
    private final UserRepository userRepository;
    private final RedisTemplate<String, Object> redisTemplate;

    // Keys
    private static final String KEY_PREFIX = "movie:";
    private static final String KEY_LIKES = ":likes";
    private static final String KEY_DISLIKES = ":dislikes";
    private static final long CACHE_TTL_MINUTES = 60;

    @Override
    @Transactional
    public void toggleReaction(Long userId, Long movieId, ReactionType newType) {
        User user = userRepository.findById(userId)
                .orElseThrow(() -> new EntityNotFoundException("User not found"));

        Movie movie = movieRepository.findById(movieId)
                .orElseThrow(() -> new EntityNotFoundException("Movie not found"));

        Optional<MovieReaction> existingReactionOpt = reactionRepository.findByUserIdAndMovieId(userId, movieId);

        // Track changes for Redis
        int likeDelta = 0;
        int dislikeDelta = 0;

        if (existingReactionOpt.isPresent()) {
            MovieReaction existingReaction = existingReactionOpt.get();
            
            if (existingReaction.getType() == newType) {
                // Remove reaction (toggle off)
                reactionRepository.delete(existingReaction);
                reactionRepository.flush(); // Force DB sync
                updateMovieCounts(movie, newType, -1);
                
                if (newType == ReactionType.LIKE) likeDelta = -1;
                else dislikeDelta = -1;

            } else {
                // Change reaction (e.g., LIKE -> DISLIKE)
                ReactionType oldType = existingReaction.getType();
                existingReaction.setType(newType);
                reactionRepository.saveAndFlush(existingReaction); // Force DB sync
                
                updateMovieCounts(movie, oldType, -1);
                updateMovieCounts(movie, newType, 1);
                
                if (oldType == ReactionType.LIKE) likeDelta = -1;
                else dislikeDelta = -1;
                
                if (newType == ReactionType.LIKE) likeDelta++;
                else dislikeDelta++;
            }
        } else {
            // New reaction
            MovieReaction newReaction = new MovieReaction();
            newReaction.setUser(user);
            newReaction.setMovie(movie);
            newReaction.setType(newType);
            reactionRepository.saveAndFlush(newReaction); // Force DB sync
            
            updateMovieCounts(movie, newType, 1);
            
            if (newType == ReactionType.LIKE) likeDelta = 1;
            else dislikeDelta = 1;
        }
        
        movieRepository.saveAndFlush(movie); // Force DB sync

        // Register AFTER_COMMIT hook to update Redis
        final int finalLikeDelta = likeDelta;
        final int finalDislikeDelta = dislikeDelta;
        
        if (TransactionSynchronizationManager.isSynchronizationActive()) {
            TransactionSynchronizationManager.registerSynchronization(new TransactionSynchronization() {
                @Override
                public void afterCommit() {
                    updateRedisCounts(movieId, finalLikeDelta, finalDislikeDelta);
                }
            });
        } else {
            updateRedisCounts(movieId, finalLikeDelta, finalDislikeDelta);
        }
    }

    @Override
    public ReactionType getUserReaction(Long userId, Long movieId) {
        // Optional: Cache user specific reaction if needed, but for now DB is fine for user-specific data consistency
        return reactionRepository.findByUserIdAndMovieId(userId, movieId)
                .map(MovieReaction::getType)
                .orElse(null);
    }

    private void updateMovieCounts(Movie movie, ReactionType type, int delta) {
        if (type == ReactionType.LIKE) {
            movie.setLikeCount(Math.max(0, movie.getLikeCount() + delta));
        } else if (type == ReactionType.DISLIKE) {
            movie.setDislikeCount(Math.max(0, movie.getDislikeCount() + delta));
        }
    }

    /**
     * Updates Redis counters safely.
     * If key exists -> increment/decrement
     * If key missing -> Cache Miss (fetch from DB and set)
     */
    private void updateRedisCounts(Long movieId, int likeDelta, int dislikeDelta) {
        try {
            String likeKey = KEY_PREFIX + movieId + KEY_LIKES;
            String dislikeKey = KEY_PREFIX + movieId + KEY_DISLIKES;

            // Simple increment strategy (if key missing, Redis treats as 0 then increments)
            // But we want to match DB count. 
            // Better strategy:
            // 1. If key exists -> increment
            // 2. If key missing -> fetch from DB (which is now updated and committed) and set
            
            if (likeDelta != 0) {
                 // Check if key exists to avoid setting to 1 if it was supposed to be 101
                if (Boolean.TRUE.equals(redisTemplate.hasKey(likeKey))) {
                    redisTemplate.opsForValue().increment(likeKey, likeDelta);
                } else {
                    refreshCacheFromDb(movieId);
                }
            }

            if (dislikeDelta != 0) {
                if (Boolean.TRUE.equals(redisTemplate.hasKey(dislikeKey))) {
                    redisTemplate.opsForValue().increment(dislikeKey, dislikeDelta);
                } else {
                    refreshCacheFromDb(movieId);
                }
            }
        } catch (Exception e) {
            log.error("Failed to update Redis cache for movie {}: {}", movieId, e.getMessage());
        }
    }

    private void refreshCacheFromDb(Long movieId) {
        try {
            Movie movie = movieRepository.findById(movieId).orElse(null);
            if (movie != null) {
                String likeKey = KEY_PREFIX + movieId + KEY_LIKES;
                String dislikeKey = KEY_PREFIX + movieId + KEY_DISLIKES;

                redisTemplate.opsForValue().set(likeKey, String.valueOf(movie.getLikeCount()), CACHE_TTL_MINUTES, TimeUnit.MINUTES);
                redisTemplate.opsForValue().set(dislikeKey, String.valueOf(movie.getDislikeCount()), CACHE_TTL_MINUTES, TimeUnit.MINUTES);
                
                log.info("Refreshed Redis cache for movie {}", movieId);
            }
        } catch (Exception e) {
            log.error("Failed to refresh Redis cache from DB: {}", e.getMessage());
        }
    }
}
