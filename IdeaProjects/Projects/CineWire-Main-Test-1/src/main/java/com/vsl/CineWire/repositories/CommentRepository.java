package com.vsl.CineWire.repositories;

import com.vsl.CineWire.entities.Comment;
import org.springframework.data.jpa.repository.EntityGraph;
import org.springframework.data.jpa.repository.JpaRepository;
import org.springframework.data.jpa.repository.Query;
import org.springframework.data.repository.query.Param;

import java.util.List;

public interface CommentRepository extends JpaRepository<Comment, Long> {

    @EntityGraph(attributePaths = {"user", "replies", "replies.user"})
    @Query("select distinct c from Comment c left join c.replies r where c.movie.id = :movieId and c.parent is null order by c.createdAt desc")
    List<Comment> findTopLevelWithReplies(@Param("movieId") Long movieId);
}
