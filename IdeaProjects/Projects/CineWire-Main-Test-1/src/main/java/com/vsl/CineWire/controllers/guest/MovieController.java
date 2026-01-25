package com.vsl.CineWire.controllers.guest;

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
@RequiredArgsConstructor
@RequestMapping("/front/guest/movie")
public class MovieController {
    private final MovieService movieService;
    private final com.vsl.CineWire.repositories.CinemaRepository cinemaRepository;

    @GetMapping("/")
    public String getAllNowShowingMovie(Model model) {
        List<MovieDTO> sliderMovies = movieService.getNowShowingMovies();
        model.addAttribute("sliderMovies", sliderMovies);
        return "front/guest/index.html";
    }

    @GetMapping("/{id}/trailer")
    public String getMovieTrailer(@PathVariable Long id, Model model) {
        MovieDTO movie = movieService.getMovieTrailer(id);
        model.addAttribute("movie", movie);
        return "front/guest/trailer";
    }

    @GetMapping("/{id}/ticket")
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

        return "front/guest/ticket";
    }
}
