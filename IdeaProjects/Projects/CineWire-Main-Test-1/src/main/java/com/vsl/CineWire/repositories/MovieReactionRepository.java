package com.vsl.CineWire.repositories;

import com.vsl.CineWire.entities.MovieReaction;
import com.vsl.CineWire.entities.enums.ReactionType;
import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.stereotype.Repository;

import java.util.Optional;

@Repository
public interface MovieReactionRepository extends JpaRepository<MovieReaction, Long> {
    Optional<MovieReaction> findByUserIdAndMovieId(Long userId, Long movieId);
    long countByMovieIdAndType(Long movieId, ReactionType type);
}
