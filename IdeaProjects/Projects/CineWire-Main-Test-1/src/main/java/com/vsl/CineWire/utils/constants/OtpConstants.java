package com.vsl.CineWire.utils.constants;

public final class OtpConstants {
    private OtpConstants() {} // Prevent instantiation

    public static final String OTP_KEY_PREFIX = "otp:";
    public static final String OTP_COOLDOWN_PREFIX = "otp:cooldown:";
    public static final String OTP_IP_LIMIT_PREFIX = "otp:ip:";
    
    public static final long OTP_TTL_SECONDS = 300; // 5 minutes
    public static final long OTP_COOLDOWN_SECONDS = 60; // 1 minute
    public static final long OTP_IP_LIMIT_SECONDS = 60; // 1 minute
    
    public static final int OTP_MAX_ATTEMPTS = 5;
    public static final int MAX_REQUESTS_PER_IP = 5; // Optional IP limit
    
    public static final int OTP_LENGTH = 6;
    public static final int OTP_MIN_VALUE = 100000;
    public static final int OTP_MAX_VALUE = 999999;
}
