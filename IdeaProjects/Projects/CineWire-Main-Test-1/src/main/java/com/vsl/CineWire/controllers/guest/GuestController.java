package com.vsl.CineWire.controllers.guest;

import com.vsl.CineWire.dtos.movie.MovieDTO;
import com.vsl.CineWire.services.MovieService;
import lombok.RequiredArgsConstructor;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Controller;
import org.springframework.ui.Model;
import org.springframework.web.bind.annotation.GetMapping;

import java.util.List;

@Controller
@RequiredArgsConstructor
public class GuestController {

    // private static final Logger log =
    // LoggerFactory.getLogger(GuestController.class);

    private final MovieService movieService;

    @GetMapping("/")
    public String index(Model model) {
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
