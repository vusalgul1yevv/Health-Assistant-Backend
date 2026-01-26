package com.vsl.CineWire.controllers.user;

import com.vsl.CineWire.dtos.movie.MovieDTO;
import com.vsl.CineWire.services.CommentService;
import com.vsl.CineWire.services.MovieReactionService;
import com.vsl.CineWire.services.MovieService;
import com.vsl.CineWire.services.UserService;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Controller;
import org.springframework.ui.Model;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.servlet.mvc.support.RedirectAttributes;

import java.util.List;
import com.vsl.CineWire.entities.enums.Language;
import com.vsl.CineWire.entities.enums.AudioFormat;
import com.vsl.CineWire.entities.User;
import com.vsl.CineWire.entities.enums.ReactionType;
import java.security.Principal;
import java.util.Map;

@Controller
@RequestMapping("/user")
@RequiredArgsConstructor
public class UserController {

    private final MovieService movieService;
    private final com.vsl.CineWire.repositories.CinemaRepository cinemaRepository;
    private final MovieReactionService movieReactionService;
    private final UserService userService;
    private final CommentService commentService;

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
    public String getMovieTrailer(@PathVariable Long id, Model model, Principal principal) {
        movieService.incrementViewCount(id);
        MovieDTO movie = movieService.getMovieTrailer(id);
        model.addAttribute("movie", movie);
        model.addAttribute("comments", commentService.getCommentsForMovie(id));

        if (principal != null) {
            try {
                User user = userService.findByEmail(principal.getName());
                ReactionType reaction = movieReactionService.getUserReaction(user.getId(), id);
                model.addAttribute("userReaction", reaction);
                Map<Long, ReactionType> commentReactions = commentService.getUserReactionsForMovie(user.getId(), id);
                model.addAttribute("commentReactions", commentReactions);
                model.addAttribute("currentUserName", user.getUsername());
                model.addAttribute("currentUserId", user.getId());
            } catch (Exception e) {
            }
        }
        return "front/user/trailer";
    }

    @PostMapping("/movie/{id}/comment")
    public String addComment(@PathVariable Long id,
                             @RequestParam String content,
                             @RequestParam(required = false) Long parentId,
                             Principal principal) {
        if (principal == null) {
            return "redirect:/login";
        }

        try {
            User user = userService.findByEmail(principal.getName());
            commentService.addComment(user.getId(), id, content, parentId);
        } catch (Exception e) {
        }

        return "redirect:/user/movie/" + id + "/trailer";
    }

    @PostMapping("/comment/{commentId}/reaction")
    public String reactToComment(@PathVariable Long commentId,
                                 @RequestParam ReactionType type,
                                 @RequestParam Long movieId,
                                 Principal principal) {
        if (principal == null) {
            return "redirect:/login";
        }

        try {
            User user = userService.findByEmail(principal.getName());
            commentService.toggleReaction(user.getId(), commentId, type);
        } catch (Exception e) {
        }

        return "redirect:/user/movie/" + movieId + "/trailer";
    }

    @PostMapping("/comment/{commentId}/delete")
    public String deleteComment(@PathVariable Long commentId,
                                @RequestParam Long movieId,
                                Principal principal,
                                RedirectAttributes redirectAttributes) {
        if (principal == null) {
            return "redirect:/login";
        }

        try {
            User user = userService.findByEmail(principal.getName());
            commentService.deleteComment(user.getId(), commentId);
        } catch (Exception e) {
            redirectAttributes.addFlashAttribute("error", "Error deleting comment: " + e.getMessage());
        }

        return "redirect:/user/movie/" + movieId + "/trailer";
    }

    @PostMapping("/movie/{id}/reaction")
    public String reactToMovie(@PathVariable Long id,
                               @RequestParam ReactionType type,
                               Principal principal) {
        if (principal == null) {
            return "redirect:/login";
        }

        try {
            User user = userService.findByEmail(principal.getName());
            movieReactionService.toggleReaction(user.getId(), id, type);
        } catch (Exception e) {
        }

        return "redirect:/user/movie/" + id + "/trailer";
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
        model.addAttribute("azLocale", new java.util.Locale("az"));

        return "front/user/ticket";
    }

    @GetMapping("/checkout")
    public String checkout() {
        return "front/user/checkout";
    }
}
