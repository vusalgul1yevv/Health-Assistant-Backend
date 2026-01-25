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

import org.springframework.security.authentication.AnonymousAuthenticationToken;
import org.springframework.security.core.Authentication;
import org.springframework.security.core.authority.AuthorityUtils;
import org.springframework.security.core.context.SecurityContextHolder;
import java.util.Set;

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
        if (isAuthenticated()) {
            return redirectBasedOnRole();
        }
        return "front/guest/login";
    }

    @GetMapping("/register")
    public String registerPage(Model model) {
        if (isAuthenticated()) {
            return redirectBasedOnRole();
        }
        model.addAttribute("user", new User());
        return "front/guest/register";
    }

    private boolean isAuthenticated() {
        Authentication authentication = SecurityContextHolder.getContext().getAuthentication();
        return authentication != null 
                && authentication.isAuthenticated() 
                && !(authentication instanceof AnonymousAuthenticationToken);
    }

    private String redirectBasedOnRole() {
        Authentication authentication = SecurityContextHolder.getContext().getAuthentication();
        Set<String> roles = AuthorityUtils.authorityListToSet(authentication.getAuthorities());
        
        if (roles.contains("ROLE_ADMIN")) {
            return "redirect:/admin/";
        } else if (roles.contains("ROLE_USER")) {
            return "redirect:/user/";
        }
        return "redirect:/";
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
