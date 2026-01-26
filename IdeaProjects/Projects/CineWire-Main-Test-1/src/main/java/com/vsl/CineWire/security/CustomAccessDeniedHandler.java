package com.vsl.CineWire.security;

import jakarta.servlet.ServletException;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.servlet.http.HttpServletResponse;
import org.springframework.security.access.AccessDeniedException;
import org.springframework.security.core.Authentication;
import org.springframework.security.core.authority.AuthorityUtils;
import org.springframework.security.core.context.SecurityContextHolder;
import org.springframework.security.web.access.AccessDeniedHandler;
import org.springframework.stereotype.Component;

import java.io.IOException;
import java.util.Set;

@Component
public class CustomAccessDeniedHandler implements AccessDeniedHandler {

    @Override
    public void handle(HttpServletRequest request, HttpServletResponse response, AccessDeniedException accessDeniedException) throws IOException, ServletException {
        Authentication authentication = SecurityContextHolder.getContext().getAuthentication();
        
        if (authentication != null && authentication.isAuthenticated()) {
            Set<String> roles = normalizeRoles(AuthorityUtils.authorityListToSet(authentication.getAuthorities()));
            
            if (roles.contains("ADMIN")) {
                response.sendRedirect("/admin/");
                return;
            } else if (roles.contains("USER")) {
                response.sendRedirect("/user/");
                return;
            }
        }
        
        // Fallback for other cases (or if not authenticated but denied for some reason)
        response.sendRedirect("/"); 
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
