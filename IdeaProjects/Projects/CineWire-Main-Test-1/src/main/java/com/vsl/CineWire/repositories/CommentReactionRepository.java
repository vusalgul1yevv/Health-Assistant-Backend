package com.vsl.CineWire.repositories;

import com.vsl.CineWire.entities.CommentReaction;
import org.springframework.data.jpa.repository.JpaRepository;

import java.util.List;
import java.util.Optional;

public interface CommentReactionRepository extends JpaRepository<CommentReaction, Long> {
    Optional<CommentReaction> findByUserIdAndCommentId(Long userId, Long commentId);
    List<CommentReaction> findByUserIdAndCommentMovieId(Long userId, Long movieId);
    void deleteByCommentId(Long commentId);
}
