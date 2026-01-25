package com.vsl.CineWire.repositories;

import com.vsl.CineWire.entities.Cinema;
import org.springframework.data.jpa.repository.JpaRepository;

public interface CinemaRepository extends JpaRepository<Cinema, Long> {
}
