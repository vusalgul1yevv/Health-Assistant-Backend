package com.vsl.CineWire.services.impl;

import com.vsl.CineWire.dtos.movie.MovieDTO;
import com.vsl.CineWire.entities.Movie;
import com.vsl.CineWire.entities.enums.MovieStatus;
import com.vsl.CineWire.repositories.MovieRepository;
import com.vsl.CineWire.services.MovieService;
import jakarta.persistence.EntityNotFoundException;
import lombok.RequiredArgsConstructor;
import org.modelmapper.ModelMapper;
import org.springframework.data.redis.core.RedisTemplate;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.stream.Collectors;

@Service
@RequiredArgsConstructor
public class MovieServiceImpl implements MovieService {
    private final MovieRepository movieRepository;
    private final com.vsl.CineWire.repositories.ScreeningRepository screeningRepository;
    private final ModelMapper modelMapper;
    private final RedisTemplate<String, Object> redisTemplate;
    
    // Keys match those in MovieReactionServiceImpl
    private static final String KEY_PREFIX = "movie:";
    private static final String KEY_LIKES = ":likes";
    private static final String KEY_DISLIKES = ":dislikes";

    @Override
    public List<com.vsl.CineWire.entities.Screening> getMovieScreenings(Long movieId) {
        return screeningRepository.findByMovieIdAndActiveTrue(movieId);
    }

    @Override
    public List<MovieDTO> getNowShowingMovies() {
        return movieRepository.findByNowShowingTrueOrStatusOrderByReleaseDateDesc(MovieStatus.NOW_SHOWING)
                .stream()
                .map(this::mapToDtoWithRedisCounts)
                .collect(Collectors.toList());
    }

    @Override
    public List<MovieDTO> getComingSoonMovies() {
        return List.of();
    }

    @Override
    public void incrementViewCount(Long movieId) {
        movieRepository.incrementViewCount(movieId);
    }

    @Override
    public MovieDTO getMovieTrailer(Long movieTrailerId) {
        Movie movieTrailer = movieRepository
                .findById(movieTrailerId)
                .orElseThrow(() -> new RuntimeException("Movie not found"));
        MovieDTO movieDTO = mapToDtoWithRedisCounts(movieTrailer);

        // Construct embed URL
        String videoId = movieTrailer.getTrailerYoutubeId();
        if (videoId != null && !videoId.isBlank()) {
            // Sanitize input (remove quotes, whitespace)
            videoId = videoId.trim().replace("\"", "").replace("'", "");

            if (videoId.contains("youtube.com") || videoId.contains("youtu.be")) {
                if (videoId.contains("v=")) {
                    videoId = videoId.substring(videoId.indexOf("v=") + 2);
                    if (videoId.contains("&")) {
                        videoId = videoId.substring(0, videoId.indexOf("&"));
                    }
                } else if (videoId.contains("embed/")) {
                    videoId = videoId.substring(videoId.indexOf("embed/") + 6);
                    if (videoId.contains("?")) {
                        videoId = videoId.substring(0, videoId.indexOf("?"));
                    }
                } else if (videoId.contains("youtu.be/")) {
                    videoId = videoId.substring(videoId.lastIndexOf("/") + 1);
                    if (videoId.contains("?")) {
                        videoId = videoId.substring(0, videoId.indexOf("?"));
                    }
                }
            }

            movieDTO.setTrailerEmbedUrl("https://www.youtube.com/embed/" + videoId
                    + "?autoplay=1&mute=0&rel=0&modestbranding=1&showinfo=0&iv_load_policy=3&disablekb=0&fs=1&controls=1");
        }

        return movieDTO;
    }

    private MovieDTO mapToDtoWithRedisCounts(Movie movie) {
        MovieDTO dto = modelMapper.map(movie, MovieDTO.class);
        dto.setViewCount(movie.getViewCount());
        dto.setLikeCount(movie.getLikeCount());
        dto.setDislikeCount(movie.getDislikeCount());
        
        try {
            String likeKey = KEY_PREFIX + movie.getId() + KEY_LIKES;
            Object cachedLikes = redisTemplate.opsForValue().get(likeKey);
            if (cachedLikes != null) {
                dto.setLikeCount(Integer.parseInt(cachedLikes.toString()));
            } else {
                redisTemplate.opsForValue().set(likeKey, String.valueOf(dto.getLikeCount()));
            }

            String dislikeKey = KEY_PREFIX + movie.getId() + KEY_DISLIKES;
            Object cachedDislikes = redisTemplate.opsForValue().get(dislikeKey);
            if (cachedDislikes != null) {
                dto.setDislikeCount(Integer.parseInt(cachedDislikes.toString()));
            } else {
                redisTemplate.opsForValue().set(dislikeKey, String.valueOf(dto.getDislikeCount()));
            }
        } catch (Exception e) {
        }
        
        return dto;
    }

    @Override
    public String getTrailerEmbedUrl(Long movieId) {
        Movie movie = movieRepository
                .findById(movieId)
                .orElseThrow(() -> new EntityNotFoundException("Movie not found: " + movieId));
        ;

        String youtubeId = movie.getTrailerYoutubeId();

        if (youtubeId == null || youtubeId.isBlank()) {
            return null;
        }

        return "https://www.youtube.com/embed/"
                + youtubeId
                + "?autoplay=1&mute=1&rel=0&modestbranding=1&showinfo=0&iv_load_policy=3&disablekb=0&fs=1&controls=1";
    }
}
