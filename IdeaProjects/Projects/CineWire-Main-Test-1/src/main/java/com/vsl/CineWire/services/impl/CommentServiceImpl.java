package com.vsl.CineWire.services.impl;

import com.vsl.CineWire.entities.Comment;
import com.vsl.CineWire.entities.CommentReaction;
import com.vsl.CineWire.entities.Movie;
import com.vsl.CineWire.entities.User;
import com.vsl.CineWire.entities.enums.ReactionType;
import com.vsl.CineWire.repositories.CommentReactionRepository;
import com.vsl.CineWire.repositories.CommentRepository;
import com.vsl.CineWire.repositories.MovieRepository;
import com.vsl.CineWire.repositories.UserRepository;
import com.vsl.CineWire.services.CommentService;
import jakarta.persistence.EntityNotFoundException;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import java.util.Comparator;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.Optional;

@Service
@RequiredArgsConstructor
public class CommentServiceImpl implements CommentService {

    private final CommentRepository commentRepository;
    private final CommentReactionRepository commentReactionRepository;
    private final MovieRepository movieRepository;
    private final UserRepository userRepository;

    @Override
    public List<Comment> getCommentsForMovie(Long movieId) {
        List<Comment> comments = commentRepository.findTopLevelWithReplies(movieId);
        for (Comment comment : comments) {
            if (comment.getReplies() != null) {
                comment.getReplies().sort(Comparator.comparing(Comment::getCreatedAt));
            }
        }
        return comments;
    }

    @Override
    @Transactional
    public void addComment(Long userId, Long movieId, String content, Long parentId) {
        if (content == null || content.trim().isEmpty()) {
            return;
        }

        User user = userRepository.findById(userId)
                .orElseThrow(() -> new EntityNotFoundException("User not found"));
        Movie movie = movieRepository.findById(movieId)
                .orElseThrow(() -> new EntityNotFoundException("Movie not found"));

        Comment comment = new Comment();
        comment.setUser(user);
        comment.setMovie(movie);
        comment.setContent(content.trim());

        if (parentId != null) {
            Comment parent = commentRepository.findById(parentId)
                    .orElseThrow(() -> new EntityNotFoundException("Parent comment not found"));
            if (!parent.getMovie().getId().equals(movieId)) {
                throw new IllegalArgumentException("Parent comment does not belong to movie");
            }
            comment.setParent(parent);
        }

        commentRepository.save(comment);
    }

    @Override
    @Transactional
    public void toggleReaction(Long userId, Long commentId, ReactionType newType) {
        User user = userRepository.findById(userId)
                .orElseThrow(() -> new EntityNotFoundException("User not found"));
        Comment comment = commentRepository.findById(commentId)
                .orElseThrow(() -> new EntityNotFoundException("Comment not found"));

        Optional<CommentReaction> existingReactionOpt = commentReactionRepository.findByUserIdAndCommentId(userId, commentId);

        int likeDelta = 0;
        int dislikeDelta = 0;

        if (existingReactionOpt.isPresent()) {
            CommentReaction existingReaction = existingReactionOpt.get();

            if (existingReaction.getType() == newType) {
                commentReactionRepository.delete(existingReaction);
                if (newType == ReactionType.LIKE) likeDelta = -1;
                else dislikeDelta = -1;
            } else {
                ReactionType oldType = existingReaction.getType();
                existingReaction.setType(newType);
                commentReactionRepository.save(existingReaction);

                if (oldType == ReactionType.LIKE) likeDelta = -1;
                else dislikeDelta = -1;

                if (newType == ReactionType.LIKE) likeDelta++;
                else dislikeDelta++;
            }
        } else {
            CommentReaction newReaction = new CommentReaction();
            newReaction.setUser(user);
            newReaction.setComment(comment);
            newReaction.setType(newType);
            commentReactionRepository.save(newReaction);

            if (newType == ReactionType.LIKE) likeDelta = 1;
            else dislikeDelta = 1;
        }

        if (likeDelta != 0) {
            comment.setLikeCount(Math.max(0, comment.getLikeCount() + likeDelta));
        }
        if (dislikeDelta != 0) {
            comment.setDislikeCount(Math.max(0, comment.getDislikeCount() + dislikeDelta));
        }

        commentRepository.save(comment);
    }

    @Override
    public ReactionType getUserReaction(Long userId, Long commentId) {
        return commentReactionRepository.findByUserIdAndCommentId(userId, commentId)
                .map(CommentReaction::getType)
                .orElse(null);
    }

    @Override
    public Map<Long, ReactionType> getUserReactionsForMovie(Long userId, Long movieId) {
        List<CommentReaction> reactions = commentReactionRepository.findByUserIdAndCommentMovieId(userId, movieId);
        Map<Long, ReactionType> result = new HashMap<>();
        for (CommentReaction reaction : reactions) {
            result.put(reaction.getComment().getId(), reaction.getType());
        }
        return result;
    }

    @Override
    @Transactional
    public void deleteComment(Long userId, Long commentId) {
        Comment comment = commentRepository.findById(commentId)
                .orElseThrow(() -> new EntityNotFoundException("Comment not found"));
        
        if (!comment.getUser().getId().equals(userId)) {
            throw new SecurityException("You can only delete your own comments");
        }
        
        // Əgər comment-in reply-ləri varsa, onları da sil
        if (comment.getReplies() != null && !comment.getReplies().isEmpty()) {
            for (Comment reply : comment.getReplies()) {
                // Əvvəlcə reply-nin reaction-larını sil
                commentReactionRepository.deleteByCommentId(reply.getId());
                commentRepository.delete(reply);
            }
        }
        
        // Comment-in reaction-larını sil
        commentReactionRepository.deleteByCommentId(commentId);
        
        // Comment-i sil
        commentRepository.delete(comment);
    }
}
