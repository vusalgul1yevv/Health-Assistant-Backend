package com.vsl.CineWire.security;

import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.security.config.annotation.web.builders.HttpSecurity;
import org.springframework.security.config.annotation.web.configuration.EnableWebSecurity;
import org.springframework.security.crypto.bcrypt.BCryptPasswordEncoder;
import org.springframework.security.crypto.password.PasswordEncoder;
import org.springframework.security.web.SecurityFilterChain;

@Configuration
@EnableWebSecurity
public class SecurityConfig {

        @Bean
        public PasswordEncoder passwordEncoder() {
                return new BCryptPasswordEncoder();
        }

        @Bean
        public SecurityFilterChain filterChain(HttpSecurity http) throws Exception {

                http
                                .csrf(csrf -> csrf.disable())
                                .authorizeHttpRequests(auth -> auth

                                                // 🔓 Public / guest
                                                .requestMatchers(
                                                                "/",
                                                                "/login",
                                                                "/register",
                                                                "/auth/send-otp",
                                                                "/front/guest/**", // allow all guest
                                                                                   // templates/fragments if any
                                                                "/front/css/**", // specific css path
                                                                "/front/js/**", // specific js path
                                                                "/css/**", // general css
                                                                "/js/**", // general js
                                                                "/images/**",
                                                                "/assets/**")
                                                .permitAll()

                                                // 👤 USER → USER + ADMIN girə bilər
                                                .requestMatchers("/user/**")
                                                .hasAnyRole("USER", "ADMIN")

                                                // 👑 ADMIN → yalnız ADMIN
                                                .requestMatchers("/admin/**")
                                                .hasRole("ADMIN")

                                                // ❗ digərləri auth olsun
                                                .anyRequest().authenticated())

                                .formLogin(form -> form
                                                .loginPage("/login")
                                                .defaultSuccessUrl("/user/dashboard", false)
                                                .permitAll())

                                .logout(logout -> logout
                                                .logoutSuccessUrl("/login?logout")
                                                .permitAll());

                return http.build();
        }
}
