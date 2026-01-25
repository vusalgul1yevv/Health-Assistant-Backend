package com.vsl.CineWire.controllers.user;

import com.vsl.CineWire.dtos.movie.MovieDTO;
import com.vsl.CineWire.services.MovieService;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Controller;
import org.springframework.ui.Model;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.RequestMapping;

import java.util.List;
import com.vsl.CineWire.entities.enums.Language;
import com.vsl.CineWire.entities.enums.AudioFormat;

@Controller
@RequestMapping("/user")
@RequiredArgsConstructor
public class UserController {

    private final MovieService movieService;
    private final com.vsl.CineWire.repositories.CinemaRepository cinemaRepository;

    @GetMapping("/")
    public String index(Model model) {
        List<MovieDTO> sliderMovies = movieService.getNowShowingMovies();
        model.addAttribute("sliderMovies", sliderMovies);
        return "front/user/index";
    }

    @GetMapping("/dashboard")
    public String dashboard() {
        return "front/user/dashboard";
    }

    @GetMapping("/trailer")
    public String trailer() {
        return "front/user/trailer";
    }

    @GetMapping("/movie/{id}/trailer")
    public String getMovieTrailer(@PathVariable Long id, Model model) {
        movieService.incrementViewCount(id);
        MovieDTO movie = movieService.getMovieTrailer(id);
        model.addAttribute("movie", movie);
        return "front/user/trailer";
    }

    @GetMapping("/ticket")
    public String ticket() {
        return "front/user/ticket";
    }

    @GetMapping("/movie/{id}/ticket")
    public String getMovieTicket(@PathVariable Long id, Model model) {
        MovieDTO movie = movieService.getMovieTrailer(id);
        model.addAttribute("movie", movie);

        List<com.vsl.CineWire.entities.Screening> screenings = movieService.getMovieScreenings(id);
        model.addAttribute("screenings", screenings);

        List<com.vsl.CineWire.entities.Cinema> cinemas = cinemaRepository.findAll();
        model.addAttribute("cinemas", cinemas);

        List<java.time.LocalDate> uniqueDates = screenings.stream()
                .map(s -> s.getStartTime().toLocalDate())
                .distinct()
                .sorted()
                .collect(java.util.stream.Collectors.toList());
        model.addAttribute("uniqueDates", uniqueDates);

        // Prepared model attributes for template rendering
        model.addAttribute("languages", Language.values());
        model.addAttribute("dubbedFormat", AudioFormat.DUBBED);

        return "front/user/ticket";
    }

    @GetMapping("/checkout")
    public String checkout() {
        return "front/user/checkout";
    }
}
