package com.vsl.CineWire.security;

import jakarta.servlet.ServletException;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import org.springframework.security.core.Authentication;
import org.springframework.security.core.authority.AuthorityUtils;
import org.springframework.security.web.authentication.AuthenticationSuccessHandler;
import org.springframework.stereotype.Component;

import java.io.IOException;
import java.util.Set;

@Component
public class CustomAuthenticationSuccessHandler implements AuthenticationSuccessHandler {

    @Override
    public void onAuthenticationSuccess(HttpServletRequest request, HttpServletResponse response, Authentication authentication) throws IOException, ServletException {
        Set<String> roles = normalizeRoles(AuthorityUtils.authorityListToSet(authentication.getAuthorities()));

        if (roles.contains("ADMIN")) {
            response.sendRedirect("/admin/");
        } else if (roles.contains("USER")) {
            response.sendRedirect("/user/");
        } else {
            response.sendRedirect("/");
        }
    }

    private Set<String> normalizeRoles(Set<String> roles) {
        return roles.stream()
                .map(role -> {
                    String normalized = role;
                    while (normalized.startsWith("ROLE_")) {
                        normalized = normalized.substring(5);
                    }
                    return normalized;
                })
                .collect(java.util.stream.Collectors.toSet());
    }
}
