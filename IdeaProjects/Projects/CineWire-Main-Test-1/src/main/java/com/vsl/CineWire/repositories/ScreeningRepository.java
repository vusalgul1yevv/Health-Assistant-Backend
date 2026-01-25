package com.vsl.CineWire.repositories;

import com.vsl.CineWire.entities.Cinema;
import com.vsl.CineWire.entities.Movie;
import com.vsl.CineWire.entities.Screening;
import com.vsl.CineWire.entities.enums.AudioFormat;
import com.vsl.CineWire.entities.enums.Language;
import org.springframework.data.jpa.repository.JpaRepository;

import java.time.LocalDateTime;
import java.util.List;

public interface ScreeningRepository extends JpaRepository<Screening, Long> {

    List<Screening> findByMovieAndCinemaAndActiveTrueOrderByStartTimeAsc(Movie movie, Cinema cinema);

    List<Screening> findByMovieAndCinemaAndLanguageAndAudioFormatAndStartTimeBetweenAndActiveTrueOrderByStartTimeAsc(
            Movie movie,
            Cinema cinema,
            Language language,
            AudioFormat audioFormat,
            LocalDateTime startOfDay,
            LocalDateTime endOfDay);

    List<Screening> findByMovieIdAndActiveTrue(Long movieId);
}
