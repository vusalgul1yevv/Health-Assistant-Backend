package com.vsl.CineWire.config;

import com.vsl.CineWire.entities.Movie;
import com.vsl.CineWire.entities.User;
import com.vsl.CineWire.entities.enums.ReactionType;
import com.vsl.CineWire.repositories.MovieRepository;
import com.vsl.CineWire.repositories.UserRepository;
import com.vsl.CineWire.services.MovieReactionService;
import lombok.RequiredArgsConstructor;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.boot.CommandLineRunner;
import org.springframework.data.redis.core.RedisTemplate;
import org.springframework.stereotype.Component;
import org.springframework.transaction.annotation.Transactional;

@Component
@RequiredArgsConstructor
public class ReactionDebugRunner implements CommandLineRunner {

    private static final Logger log = LoggerFactory.getLogger(ReactionDebugRunner.class);

    private final MovieReactionService reactionService;
    private final MovieRepository movieRepository;
    private final UserRepository userRepository;
    private final RedisTemplate<String, Object> redisTemplate;

    @Override
    public void run(String... args) throws Exception {
        log.warn("=================================================");
        log.warn("STARTING REACTION SYSTEM DIAGNOSTIC TEST");
        log.warn("=================================================");

        try {
            // 1. Find a test user and movie
            User user = userRepository.findAll().stream().findFirst().orElse(null);
            Movie movie = movieRepository.findAll().stream().findFirst().orElse(null);

            if (user == null || movie == null) {
                log.error("❌ Cannot run test: User or Movie not found in DB.");
                return;
            }

            log.info("🧪 Test Subject: User ID={}, Movie ID={}", user.getId(), movie.getId());
            log.info("📊 Initial State - DB Like Count: {}", movie.getLikeCount());

            // 2. Perform Reaction (LIKE)
            log.info("🔄 ACTION: Toggling LIKE...");
            reactionService.toggleReaction(user.getId(), movie.getId(), ReactionType.LIKE);

            // Wait a bit for async operations if any (though our Redis update is sync after commit)
            Thread.sleep(500);

            // 3. Verify DB Update
            // We need to fetch a fresh entity to see changes
            Movie updatedMovie = movieRepository.findById(movie.getId()).orElseThrow();
            log.info("📊 Post-Action State - DB Like Count: {}", updatedMovie.getLikeCount());

            if (updatedMovie.getLikeCount() != movie.getLikeCount()) {
                log.info("✅ DB Update Success: Count changed.");
            } else {
                log.error("❌ DB Update FAILED: Count did not change!");
            }

            // 4. Verify Redis Update
            String redisKey = "movie:" + movie.getId() + ":likes";
            Object redisVal = redisTemplate.opsForValue().get(redisKey);
            log.info("📊 Redis State - Key: {}, Value: {}", redisKey, redisVal);

            if (redisVal != null && Integer.parseInt(redisVal.toString()) == updatedMovie.getLikeCount()) {
                log.info("✅ Redis Sync Success: Matches DB count.");
            } else {
                log.error("❌ Redis Sync FAILED: Expected {}, Got {}", updatedMovie.getLikeCount(), redisVal);
            }
            
            // 5. Cleanup (Toggle back to restore state)
            log.info("🔄 ACTION: Reverting changes (Toggle again)...");
            reactionService.toggleReaction(user.getId(), movie.getId(), ReactionType.LIKE);
            
            log.warn("=================================================");
            log.warn("DIAGNOSTIC TEST COMPLETE");
            log.warn("=================================================");

        } catch (Exception e) {
            log.error("❌ TEST CRASHED", e);
        }
    }
}
