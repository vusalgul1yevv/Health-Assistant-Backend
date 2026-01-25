package com.vsl.CineWire.services;

public interface OtpService {
    void generateAndSendOtp(String email);
    void validateOtp(String email, String otpCode);
    void invalidateOtp(String email);
}
