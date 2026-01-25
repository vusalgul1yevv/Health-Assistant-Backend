package com.vsl.CineWire.services.impl;

import com.vsl.CineWire.dtos.movie.MovieDTO;
import com.vsl.CineWire.entities.Movie;
import com.vsl.CineWire.entities.enums.MovieStatus;
import com.vsl.CineWire.repositories.MovieRepository;
import com.vsl.CineWire.services.MovieService;
import jakarta.persistence.EntityNotFoundException;
import lombok.RequiredArgsConstructor;
import org.modelmapper.ModelMapper;
import org.springframework.stereotype.Service;

import java.util.List;
import java.util.stream.Collectors;

@Service
@RequiredArgsConstructor
public class MovieServiceImpl implements MovieService {
    private final MovieRepository movieRepository;
    private final com.vsl.CineWire.repositories.ScreeningRepository screeningRepository;
    private final ModelMapper modelMapper;

    @Override
    public List<com.vsl.CineWire.entities.Screening> getMovieScreenings(Long movieId) {
        return screeningRepository.findByMovieIdAndActiveTrue(movieId);
    }

    @Override
    public List<MovieDTO> getNowShowingMovies() {
        return movieRepository.findByNowShowingTrueOrStatusOrderByReleaseDateDesc(MovieStatus.NOW_SHOWING)
                .stream()
                .map(movie -> modelMapper.map(movie, MovieDTO.class))
                .collect(Collectors.toList());
    }

    @Override
    public List<MovieDTO> getComingSoonMovies() {
        return List.of();
    }

    @Override
    public MovieDTO getMovieTrailer(Long movieTrailerId) {
        Movie movieTrailer = movieRepository
                .findById(movieTrailerId)
                .orElseThrow(() -> new RuntimeException("Movie not found"));
        MovieDTO movieDTO = modelMapper.map(movieTrailer, MovieDTO.class);

        // Construct embed URL
        String videoId = movieTrailer.getTrailerYoutubeId();
        if (videoId != null && !videoId.isBlank()) {
            // Sanitize input (remove quotes, whitespace)
            videoId = videoId.trim().replace("\"", "").replace("'", "");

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

            movieDTO.setTrailerEmbedUrl("https://www.youtube.com/embed/" + videoId
                    + "?autoplay=1&mute=0&rel=0&modestbranding=1&showinfo=0&iv_load_policy=3&disablekb=0&fs=1&controls=1");
        }

        return movieDTO;
    }

    @Override
    public String getTrailerEmbedUrl(Long movieId) {
        Movie movie = movieRepository
                .findById(movieId)
                .orElseThrow(() -> new EntityNotFoundException("Movie not found: " + movieId));
        ;

        String youtubeId = movie.getTrailerYoutubeId();

        if (youtubeId == null || youtubeId.isBlank()) {
            return null;
        }

        return "https://www.youtube.com/embed/"
                + youtubeId
                + "?autoplay=1&mute=1&rel=0&modestbranding=1&showinfo=0&iv_load_policy=3&disablekb=0&fs=1&controls=1";
    }
}

// @Override
// public List<MovieDTO> showAllMovies() {
// return movieRepository.findAll().stream()
// .map(movie -> modelMapper.map(movie, MovieDTO.class))
// .collect(Collectors.toList());
// }

// @Override
// public void createMovie(com.vsl.CineWire.dtos.movie.MovieCreateDTO
// movieCreateDTO) {
// com.vsl.CineWire.entities.Movie movie = modelMapper.map(movieCreateDTO,
// com.vsl.CineWire.entities.Movie.class);
// // Default status if not mapped or logic to derive it
// if (movie.getStatus() == null) {
// movie.setStatus(com.vsl.CineWire.entities.enums.MovieStatus.COMING_SOON);
// }
// movieRepository.save(movie);
// }
//
// @Override
// public void updateMovie(Long id, com.vsl.CineWire.dtos.movie.MovieUpdateDTO
// movieUpdateDTO) {
// com.vsl.CineWire.entities.Movie movie = movieRepository.findById(id)
// .orElseThrow(() -> new RuntimeException("Movie not found with id: " + id));
//
// modelMapper.map(movieUpdateDTO, movie);
// movieRepository.save(movie);
// }
//
