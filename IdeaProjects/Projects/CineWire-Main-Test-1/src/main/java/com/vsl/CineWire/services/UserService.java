package com.vsl.CineWire.services;

import com.vsl.CineWire.entities.User;

public interface UserService {
    User registerUser(User user);

    User findByEmail(String email);
}
