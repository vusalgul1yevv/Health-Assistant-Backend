package com.vsl.CineWire.controllers.guest;

import com.vsl.CineWire.dtos.movie.MovieDTO;
import com.vsl.CineWire.services.MovieService;
import lombok.RequiredArgsConstructor;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Controller;
import org.springframework.ui.Model;
import org.springframework.web.bind.annotation.GetMapping;

import org.springframework.security.authentication.AnonymousAuthenticationToken;
import org.springframework.security.core.Authentication;
import org.springframework.security.core.authority.AuthorityUtils;
import org.springframework.security.core.context.SecurityContextHolder;

import java.util.List;
import java.util.Set;

@Controller
@RequiredArgsConstructor
public class GuestController {

    // private static final Logger log =
    // LoggerFactory.getLogger(GuestController.class);

    private final MovieService movieService;

    @GetMapping("/")
    public String index(Model model) {
        if (isAuthenticated()) {
            return redirectBasedOnRole();
        }

        List<MovieDTO> sliderMovies = movieService.getNowShowingMovies();
        // log.info("Hero sliderMovies size={}", sliderMovies != null ?
        // sliderMovies.size() : null);
        if (sliderMovies != null) {
            sliderMovies.stream().limit(5)
                    .forEach(m -> System.out.println("MovieDTO id=" + m.getId() + " title=" + m.getTitle()));
        }
        model.addAttribute("sliderMovies", sliderMovies);
        return "front/guest/index";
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

    @GetMapping("/front/guest/trailer")
    public String trailer() {
        return "front/guest/trailer";
    }

    @GetMapping("/front/guest/ticket")
    public String ticket() {
        return "front/guest/ticket";
    }

    @GetMapping("/front/guest/checkout")
    public String checkout() {
        return "front/guest/checkout";
    }
}
