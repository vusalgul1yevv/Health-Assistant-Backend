package com.vsl.CineWire.controllers.dashboard;

import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Controller;
import org.springframework.ui.Model;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RequestMapping;

import com.vsl.CineWire.entities.enums.MovieStatus;
import com.vsl.CineWire.repositories.MovieRepository;
import com.vsl.CineWire.dtos.movie.MovieCreateDTO;

import jakarta.validation.Valid;
import org.springframework.web.bind.annotation.ModelAttribute;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.validation.BindingResult;
@Controller
@RequiredArgsConstructor
@RequestMapping("/dashboard/movie")
public class MovieManagementController {
    private final MovieRepository movieRepository;

    @GetMapping("/all")
    public String all(Model model) {
        model.addAttribute("title", "Bütün filmlər");
        model.addAttribute("redirectPath", "/dashboard/movie/all");
        model.addAttribute("movies", movieRepository.findAllByOrderByReleaseDateDesc());
        return "dashboard/movies";
    }

    @GetMapping("/now-showing")
    public String nowShowing(Model model) {
        model.addAttribute("title", "Nümayiş etdirilən");
        model.addAttribute("redirectPath", "/dashboard/movie/now-showing");
        model.addAttribute("movies", movieRepository.findByNowShowingTrueOrStatusOrderByReleaseDateDesc(MovieStatus.NOW_SHOWING));
        return "dashboard/movies";
    }

    @GetMapping("/coming-soon")
    public String comingSoon(Model model) {
        model.addAttribute("title", "Tezliklə gələcəklər");
        model.addAttribute("redirectPath", "/dashboard/movie/coming-soon");
        model.addAttribute("movies", movieRepository.findByStatusOrderByReleaseDateDesc(MovieStatus.COMING_SOON));
        return "dashboard/movies";
    }

    @GetMapping("/archived")
    public String archived(Model model) {
        model.addAttribute("title", "Artıq nümayiş etdirilməyənlər");
        model.addAttribute("redirectPath", "/dashboard/movie/archived");
        model.addAttribute("movies", movieRepository.findByStatusOrderByReleaseDateDesc(MovieStatus.ARCHIVED));
        return "dashboard/movies";
    }

    @GetMapping("/add")
    public String add(Model model) {
        if (!model.containsAttribute("form")) {
            MovieCreateDTO form = new MovieCreateDTO();
            form.setNowShowing(Boolean.FALSE);
            model.addAttribute("form", form);
        }
        return "dashboard/movie_add";
    }

    @PostMapping("/add")
    public String addPost(@Valid @ModelAttribute("form") MovieCreateDTO form,
                          BindingResult bindingResult,
                          Model model) {
        if (bindingResult.hasErrors()) {
            return "dashboard/movie_add";
        }

        com.vsl.CineWire.entities.Movie movie = new com.vsl.CineWire.entities.Movie();
        movie.setTitle(form.getTitle());
        movie.setDescription(form.getDescription());
        movie.setDurationMinutes(form.getDurationMinutes());
        movie.setReleaseDate(form.getReleaseDate());
        movie.setGenres(form.getGenres());
        movie.setPosterUrl(form.getPosterUrl());
        movie.setBackdropUrl(form.getBackdropUrl());
        movie.setNowShowing(Boolean.TRUE.equals(form.getNowShowing()));

        String trailer = form.getTrailerYoutubeId();
        movie.setTrailerYoutubeId(extractYoutubeId(trailer));

        movie.setStatus(Boolean.TRUE.equals(form.getNowShowing()) ? MovieStatus.NOW_SHOWING : MovieStatus.COMING_SOON);

        movieRepository.save(movie);

        return "redirect:/dashboard/movie/all?created=1";
    }

    @GetMapping("/details/{id}")
    public String details(@PathVariable long id, Model model) {
        model.addAttribute("movie", movieRepository.findById(id).orElse(null));
        return "dashboard/movie_details";
    }

    @GetMapping("/delete/{id}")
    public String delete(@PathVariable long id, @RequestParam(required = false) String redirect) {
        movieRepository.deleteById(id);
        return "redirect:" + (redirect != null && !redirect.isBlank() ? redirect : "/dashboard/movie/all");
    }

    private String extractYoutubeId(String input) {
        if (input == null) return null;
        String videoId = input.trim().replace("\"", "").replace("'", "");
        if (videoId.contains("youtube.com") || videoId.contains("youtu.be")) {
            if (videoId.contains("v=")) {
                videoId = videoId.substring(videoId.indexOf("v=") + 2);
                if (videoId.contains("&")) {
                    videoId = videoId.substring(0, videoId.indexOf("&"));
                }
            } else if (videoId.contains("embed/")) {
                videoId = videoId.substring(videoId.indexOf("embed/") + 6);
                if (videoId.contains("?")) {
                    videoId = videoId.substring(0, videoId.indexOf("?"));
                }
            } else if (videoId.contains("youtu.be/")) {
                videoId = videoId.substring(videoId.lastIndexOf("/") + 1);
                if (videoId.contains("?")) {
                    videoId = videoId.substring(0, videoId.indexOf("?"));
                }
            }
        }
        return videoId;
    }
}
