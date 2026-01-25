package com.vsl.CineWire.services;

import com.vsl.CineWire.dtos.booking.BookingRequestDTO;
import com.vsl.CineWire.entities.Ticket;
import com.vsl.CineWire.dtos.booking.BookSeatDTO;

import java.util.List;

public interface BookingService {
    List<BookSeatDTO> getTakenSeats(Long screeningId);

    List<Ticket> createBooking(BookingRequestDTO request);
}
