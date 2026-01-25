package com.vsl.CineWire.controllers.guest;

import com.vsl.CineWire.dtos.movie.MovieDTO;
import com.vsl.CineWire.entities.User;
import com.vsl.CineWire.entities.enums.ReactionType;
import com.vsl.CineWire.services.MovieReactionService;
import com.vsl.CineWire.services.MovieService;
import com.vsl.CineWire.services.UserService;
import lombok.RequiredArgsConstructor;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Controller;
import org.springframework.ui.Model;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.servlet.mvc.support.RedirectAttributes;

import java.security.Principal;
import java.util.List;

import com.vsl.CineWire.entities.enums.Language;
import com.vsl.CineWire.entities.enums.AudioFormat;

@Controller
@RequiredArgsConstructor
@RequestMapping("/front/guest/movie")
public class MovieController {
    private static final Logger log = LoggerFactory.getLogger(MovieController.class);
    private final MovieService movieService;
    private final com.vsl.CineWire.repositories.CinemaRepository cinemaRepository;
    private final MovieReactionService movieReactionService;
    private final UserService userService;

    @GetMapping("/")
    public String getAllNowShowingMovie(Model model) {
        List<MovieDTO> sliderMovies = movieService.getNowShowingMovies();
        model.addAttribute("sliderMovies", sliderMovies);
        return "front/guest/index.html";
    }

    @GetMapping("/{id}/trailer")
    public String getMovieTrailer(@PathVariable Long id, Model model, Principal principal) {
        movieService.incrementViewCount(id);
        MovieDTO movie = movieService.getMovieTrailer(id);
        model.addAttribute("movie", movie);
        
        if (principal != null) {
            try {
                User user = userService.findByEmail(principal.getName());
                ReactionType reaction = movieReactionService.getUserReaction(user.getId(), id);
                model.addAttribute("userReaction", reaction);
            } catch (Exception e) {
                // User might not be found or other error, ignore for view
            }
        }
        
        return "front/guest/trailer";
    }

    @PostMapping("/{id}/reaction")
    public String reactToMovie(@PathVariable Long id, 
                               @RequestParam ReactionType type, 
                               Principal principal,
                               RedirectAttributes redirectAttributes) {
        if (principal == null) {
             return "redirect:/login";
        }
        
        try {
             log.info("Reaction request: User={}, Movie={}, Type={}", principal.getName(), id, type);
             User user = userService.findByEmail(principal.getName());
             movieReactionService.toggleReaction(user.getId(), id, type);
             log.info("Reaction processed successfully");
        } catch (Exception e) {
             log.error("Error processing reaction", e);
             redirectAttributes.addFlashAttribute("error", "Error processing reaction: " + e.getMessage());
        }
        
        return "redirect:/front/guest/movie/" + id + "/trailer";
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
