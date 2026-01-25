package com.vsl.CineWire.repositories;

import com.vsl.CineWire.entities.Movie;
import com.vsl.CineWire.entities.enums.MovieStatus;
import org.springframework.data.jpa.repository.JpaRepository;

import java.util.List;

public interface MovieRepository extends JpaRepository<Movie, Long> {

//    List<Movie> findByNowShowingTrueOrderByReleaseDateDesc();

    List<Movie> findByNowShowingTrueOrStatusOrderByReleaseDateDesc(MovieStatus status);

    List<Movie> findByStatusOrderByReleaseDateDesc(MovieStatus status);

    List<Movie> findAllByOrderByReleaseDateDesc();
}
