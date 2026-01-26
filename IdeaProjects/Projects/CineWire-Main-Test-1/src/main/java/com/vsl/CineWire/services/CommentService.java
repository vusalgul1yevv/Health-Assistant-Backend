package com.vsl.CineWire.services;

import com.vsl.CineWire.entities.Comment;
import com.vsl.CineWire.entities.enums.ReactionType;

import java.util.List;
import java.util.Map;

public interface CommentService {
    List<Comment> getCommentsForMovie(Long movieId);
    void addComment(Long userId, Long movieId, String content, Long parentId);
    void toggleReaction(Long userId, Long commentId, ReactionType type);
    ReactionType getUserReaction(Long userId, Long commentId);
    Map<Long, ReactionType> getUserReactionsForMovie(Long userId, Long movieId);
    void deleteComment(Long userId, Long commentId);
}
