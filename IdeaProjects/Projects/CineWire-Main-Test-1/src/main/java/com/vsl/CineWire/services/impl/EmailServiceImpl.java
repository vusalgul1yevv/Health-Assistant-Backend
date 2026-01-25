package com.vsl.CineWire.services.impl;

import com.vsl.CineWire.services.EmailService;
import lombok.RequiredArgsConstructor;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.mail.SimpleMailMessage;
import org.springframework.mail.javamail.JavaMailSender;
import org.springframework.scheduling.annotation.Async;
import org.springframework.stereotype.Service;

import java.util.concurrent.CompletableFuture;

@Service
@RequiredArgsConstructor
public class EmailServiceImpl implements EmailService {

    private static final Logger log = LoggerFactory.getLogger(EmailServiceImpl.class);
    private final JavaMailSender mailSender;

    @Override
    @Async("emailExecutor")
    public CompletableFuture<Void> sendOtpEmail(String to, String otpCode) {
        try {
            SimpleMailMessage message = new SimpleMailMessage();
            message.setTo(to);
            message.setSubject("CineWire OTP Verification");
            message.setText("Your verification code is: " + otpCode + "\n\nThis code expires in 5 minutes.");
            
            mailSender.send(message);
            log.info("OTP email sent successfully to {}", to); // OTP code NOT logged
            return CompletableFuture.completedFuture(null);
        } catch (Exception e) {
            log.error("Failed to send OTP email to {}: {}", to, e.getMessage());
            return CompletableFuture.failedFuture(e);
        }
    }
}
