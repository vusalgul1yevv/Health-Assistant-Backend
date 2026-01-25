package com.vsl.CineWire.services;

import com.vsl.CineWire.dtos.movie.MovieDTO;
import java.util.List;

public interface MovieService {
    // List<MovieDTO> showAllMovies();

    List<MovieDTO> getNowShowingMovies();

    List<MovieDTO> getComingSoonMovies();

    MovieDTO getMovieTrailer(Long movieTrailerId);

    void incrementViewCount(Long movieId);

    String getTrailerEmbedUrl(Long movieId);

    List<com.vsl.CineWire.entities.Screening> getMovieScreenings(Long movieId);
}
