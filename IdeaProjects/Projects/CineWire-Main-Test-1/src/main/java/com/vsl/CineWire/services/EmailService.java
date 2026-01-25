package com.vsl.CineWire.services;

import java.util.concurrent.CompletableFuture;

public interface EmailService {
    CompletableFuture<Void> sendOtpEmail(String to, String otpCode);
}
