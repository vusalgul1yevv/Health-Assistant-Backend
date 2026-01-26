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
    private final CustomAuthenticationSuccessHandler successHandler;
    private final CustomAccessDeniedHandler accessDeniedHandler;

    public SecurityConfig(CustomAuthenticationSuccessHandler successHandler, CustomAccessDeniedHandler accessDeniedHandler) {
        this.successHandler = successHandler;
        this.accessDeniedHandler = accessDeniedHandler;
    }

    @Bean
    public PasswordEncoder passwordEncoder() {
        return new BCryptPasswordEncoder();
    }

    @Bean
    public SecurityFilterChain filterChain(HttpSecurity http) throws Exception {
        http
                .csrf(csrf -> csrf.disable())
                .authorizeHttpRequests(auth -> auth

                        // 🔓 Public Resources (CSS, JS, Images) - Always Open
                        .requestMatchers(
                                "/front/css/**",
                                "/front/js/**",
                                "/css/**",
                                "/js/**",
                                "/images/**",
                                "/assets/**",
                                "/webjars/**")
                        .permitAll()

                        // � Public Pages (Guest & Logic handled in Controller)
                        .requestMatchers(
                                "/",
                                "/login",
                                "/register",
                                "/auth/**",
                                "/front/guest/**",
                                "/front/guest/movie/**")
                        .permitAll()

                        // 👑 ADMIN → Only ADMIN
                        .requestMatchers("/admin/**")
                        .hasRole("ADMIN")
                        .requestMatchers("/dashboard/**")
                        .hasRole("ADMIN")

                        // 👤 USER → USER + ADMIN (Admin can view user pages)
                        .requestMatchers("/user/**")
                        .hasAnyRole("USER", "ADMIN")

                        // ❗ Others must be authenticated
                        .anyRequest().authenticated())

                .formLogin(form -> form
                        .loginPage("/login")
                        .successHandler(successHandler) // Custom Success Handler
                        .permitAll())

                .logout(logout -> logout
                        .logoutUrl("/logout")
                        .logoutSuccessUrl("/") // Redirect to guest home after logout
                        .invalidateHttpSession(true)
                        .deleteCookies("JSESSIONID")
                        .permitAll())

                .exceptionHandling(ex -> ex
                        .accessDeniedHandler(accessDeniedHandler)); // Handle 403 for logged-in users visiting guest pages

        return http.build();
    }
}
