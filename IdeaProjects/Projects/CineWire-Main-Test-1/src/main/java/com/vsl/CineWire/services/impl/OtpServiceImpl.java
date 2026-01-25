package com.vsl.CineWire.services.impl;

import com.vsl.CineWire.exceptions.*;
import com.vsl.CineWire.services.EmailService;
import com.vsl.CineWire.services.OtpService;
import com.vsl.CineWire.utils.constants.OtpConstants;
import lombok.RequiredArgsConstructor;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.data.redis.core.RedisTemplate;
import org.springframework.security.crypto.password.PasswordEncoder;
import org.springframework.stereotype.Service;

import java.security.SecureRandom;
import java.time.Duration;
import java.util.concurrent.TimeUnit;

@Service
@RequiredArgsConstructor
public class OtpServiceImpl implements OtpService {

    private static final Logger log = LoggerFactory.getLogger(OtpServiceImpl.class);
    private final RedisTemplate<String, Object> redisTemplate;
    private final EmailService emailService;
    private final PasswordEncoder passwordEncoder;
    private final SecureRandom secureRandom = new SecureRandom();

    @Override
    public void generateAndSendOtp(String email) {
        // 1. Normalize Email
        String normalizedEmail = email.trim().toLowerCase();
        
        checkRedisConnection();
        checkRateLimit(normalizedEmail);

        String otp = generateOtp();
        String otpHash = passwordEncoder.encode(otp);
        String key = OtpConstants.OTP_KEY_PREFIX + normalizedEmail;

        try {
            log.info(">>> GENERATING OTP for: {}", normalizedEmail);
            log.info(">>> REDIS KEY: {}", key);
            log.info(">>> GENERATED OTP CODE: {}", otp); // FOR DEBUGGING: Look at Console!

            // Save to Redis: Hash, Attempts=0
            redisTemplate.opsForHash().put(key, "hash", otpHash);
            redisTemplate.opsForHash().put(key, "attempts", "0");
            redisTemplate.expire(key, OtpConstants.OTP_TTL_SECONDS, TimeUnit.SECONDS);

            // Verify it was written
            if (Boolean.TRUE.equals(redisTemplate.hasKey(key))) {
                log.info(">>> SUCCESS: OTP saved to Redis for {}", normalizedEmail);
            } else {
                log.error(">>> FAILURE: OTP key NOT found in Redis immediately after write!");
            }

            // Set Cooldown
            String cooldownKey = OtpConstants.OTP_COOLDOWN_PREFIX + normalizedEmail;
            redisTemplate.opsForValue().set(cooldownKey, "1", Duration.ofSeconds(OtpConstants.OTP_COOLDOWN_SECONDS));

            // Send Email Async (No Rollback)
            emailService.sendOtpEmail(normalizedEmail, otp)
                    .exceptionally(ex -> {
                        log.error("Email sending failed for {}. OTP remains in Redis. Error: {}", normalizedEmail, ex.getMessage());
                        return null;
                    });

        } catch (Exception e) {
            log.error("Error during OTP generation/storage for {}", normalizedEmail, e);
            throw new RuntimeException("Failed to process OTP request");
        }
    }

    @Override
    public void validateOtp(String email, String otpCode) {
        // 1. Normalize Email
        String normalizedEmail = email.trim().toLowerCase();
        
        checkRedisConnection();
        String key = OtpConstants.OTP_KEY_PREFIX + normalizedEmail;

        log.info(">>> VALIDATING OTP for: {}", normalizedEmail);
        log.info(">>> LOOKING FOR REDIS KEY: {}", key);

        if (Boolean.FALSE.equals(redisTemplate.hasKey(key))) {
            log.error(">>> ERROR: Key not found in Redis: {}", key);
            throw new OtpExpiredException("OTP expired or not found");
        }

        String storedHash = (String) redisTemplate.opsForHash().get(key, "hash");
        String attemptsStr = (String) redisTemplate.opsForHash().get(key, "attempts");
        int attempts = attemptsStr != null ? Integer.parseInt(attemptsStr) : 0;

        log.info(">>> Current Attempts: {}", attempts);

        if (attempts >= OtpConstants.OTP_MAX_ATTEMPTS) {
            invalidateOtp(normalizedEmail);
            throw new MaxAttemptsReachedException("Maximum OTP attempts reached");
        }

        if (!passwordEncoder.matches(otpCode, storedHash)) {
            redisTemplate.opsForHash().increment(key, "attempts", 1);
            log.warn(">>> Invalid OTP Code entered");
            throw new InvalidOtpException("Invalid OTP code");
        }

        // OTP is valid - clear it
        invalidateOtp(normalizedEmail);
        log.info(">>> OTP VERIFIED SUCCESSFULLY for {}", normalizedEmail);
    }

    @Override
    public void invalidateOtp(String email) {
        try {
            redisTemplate.delete(OtpConstants.OTP_KEY_PREFIX + email.trim().toLowerCase());
        } catch (Exception e) {
            log.warn("Failed to delete OTP from Redis for {}", email);
        }
    }

    private String generateOtp() {
        int code = OtpConstants.OTP_MIN_VALUE + secureRandom.nextInt(OtpConstants.OTP_MAX_VALUE - OtpConstants.OTP_MIN_VALUE + 1);
        return String.valueOf(code);
    }

    private void checkRateLimit(String email) {
        String cooldownKey = OtpConstants.OTP_COOLDOWN_PREFIX + email;
        if (Boolean.TRUE.equals(redisTemplate.hasKey(cooldownKey))) {
            throw new RateLimitException("Please wait before requesting a new OTP");
        }
    }

    private void checkRedisConnection() {
        // Implicit check by RedisTemplate, manual check removed to prevent connection pool issues
    }
}
