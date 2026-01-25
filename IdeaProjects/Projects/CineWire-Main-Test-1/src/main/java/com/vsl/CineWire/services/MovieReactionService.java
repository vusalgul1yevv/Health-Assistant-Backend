package com.vsl.CineWire.services;

import com.vsl.CineWire.entities.enums.ReactionType;

public interface MovieReactionService {
    void toggleReaction(Long userId, Long movieId, ReactionType type);
    ReactionType getUserReaction(Long userId, Long movieId);
}
