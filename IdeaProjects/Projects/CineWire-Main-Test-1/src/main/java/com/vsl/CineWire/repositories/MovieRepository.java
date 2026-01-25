package com.vsl.CineWire.repositories;

import com.vsl.CineWire.entities.Movie;
import com.vsl.CineWire.entities.enums.MovieStatus;
import org.springframework.data.jpa.repository.JpaRepository;

import org.springframework.data.jpa.repository.Modifying;
import org.springframework.data.jpa.repository.Query;
import org.springframework.data.repository.query.Param;
import org.springframework.transaction.annotation.Transactional;

import java.util.List;

public interface MovieRepository extends JpaRepository<Movie, Long> {

    @Modifying
    @Transactional
    @Query("UPDATE Movie m SET m.viewCount = m.viewCount + 1 WHERE m.id = :id")
    void incrementViewCount(@Param("id") Long id);

//    List<Movie> findByNowShowingTrueOrderByReleaseDateDesc();

    List<Movie> findByNowShowingTrueOrStatusOrderByReleaseDateDesc(MovieStatus status);

    List<Movie> findByStatusOrderByReleaseDateDesc(MovieStatus status);

    List<Movie> findAllByOrderByReleaseDateDesc();
}
