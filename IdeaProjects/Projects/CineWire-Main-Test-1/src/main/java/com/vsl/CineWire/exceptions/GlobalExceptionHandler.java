package com.vsl.CineWire.exceptions;

import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.http.HttpStatus;
import org.springframework.ui.Model;
import org.springframework.web.bind.annotation.ControllerAdvice;
import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.bind.annotation.ResponseStatus;

@ControllerAdvice
public class GlobalExceptionHandler {

    private static final Logger log = LoggerFactory.getLogger(GlobalExceptionHandler.class);

    @ExceptionHandler(RedisConnectionException.class)
    @ResponseStatus(HttpStatus.SERVICE_UNAVAILABLE)
    public String handleRedisConnectionException(RedisConnectionException ex, Model model) {
        log.error("Redis connection error: {}", ex.getMessage());
        model.addAttribute("error", "OTP xidməti müvəqqəti olaraq əlçatmazdır. Zəhmət olmasa bir az sonra cəhd edin.");
        return "error/503"; // You might need to create this template or handle it
    }

    @ExceptionHandler(OtpExpiredException.class)
    @ResponseStatus(HttpStatus.BAD_REQUEST)
    public String handleOtpExpiredException(OtpExpiredException ex, Model model) {
        log.warn("OTP Expired: {}", ex.getMessage());
        return "redirect:/register?error=otp_expired";
    }

    @ExceptionHandler(InvalidOtpException.class)
    @ResponseStatus(HttpStatus.BAD_REQUEST)
    public String handleInvalidOtpException(InvalidOtpException ex, Model model) {
        log.warn("Invalid OTP: {}", ex.getMessage());
        return "redirect:/register?error=invalid_otp";
    }

    @ExceptionHandler(MaxAttemptsReachedException.class)
    @ResponseStatus(HttpStatus.TOO_MANY_REQUESTS)
    public String handleMaxAttemptsException(MaxAttemptsReachedException ex, Model model) {
        log.warn("Max attempts reached: {}", ex.getMessage());
        model.addAttribute("error", "Çox sayda uğursuz cəhd. Zəhmət olmasa yenidən qeydiyyatdan keçin.");
        return "redirect:/register?error=max_attempts";
    }
    
    @ExceptionHandler(RateLimitException.class)
    @ResponseStatus(HttpStatus.TOO_MANY_REQUESTS)
    public String handleRateLimitException(RateLimitException ex, Model model) {
        log.warn("Rate limit exceeded: {}", ex.getMessage());
        model.addAttribute("error", ex.getMessage());
        return "redirect:/register?error=rate_limit";
    }
}
