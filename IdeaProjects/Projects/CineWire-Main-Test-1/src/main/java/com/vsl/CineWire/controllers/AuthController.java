package com.vsl.CineWire.controllers;

import com.vsl.CineWire.entities.User;
import com.vsl.CineWire.services.OtpService;
import com.vsl.CineWire.services.UserService;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.http.ResponseEntity;
import org.springframework.stereotype.Controller;
import org.springframework.ui.Model;
import org.springframework.web.bind.annotation.*;

import java.util.Map;

@Controller
public class AuthController {

    private static final Logger log = LoggerFactory.getLogger(AuthController.class);
    private final UserService userService;
    private final OtpService otpService;

    public AuthController(UserService userService, OtpService otpService) {
        this.userService = userService;
        this.otpService = otpService;
    }

    @GetMapping("/login")
    public String loginPage() {
        return "front/guest/login"; // templates/front/guest/login.html
    }

    @GetMapping("/register")
    public String registerPage(Model model) {
        model.addAttribute("user", new User());
        return "front/guest/register"; // templates/front/guest/register.html
    }

    @PostMapping("/auth/send-otp")
    @ResponseBody
    public ResponseEntity<?> sendOtp(@RequestParam String email) {
        log.info("Received OTP request for email={}", email);
        otpService.generateAndSendOtp(email);
        return ResponseEntity.ok(Map.of("success", true, "message", "OTP sent"));
    }

    @PostMapping("/register")
    public String registerUser(@ModelAttribute("user") User user, @RequestParam("otpCode") String otpCode) {
        try {
            // 1. Verify OTP first
            otpService.validateOtp(user.getEmail(), otpCode);
            
            // 2. Register User (Password is already in 'user' object from form)
            userService.registerUser(user);
            
            return "redirect:/login?success";
        } catch (Exception e) {
            // If OTP failed or Registration failed
            return "redirect:/register?error=" + e.getMessage();
        }
    }
}
