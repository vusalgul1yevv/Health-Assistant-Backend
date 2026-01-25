package com.vsl.CineWire.controllers.api;

import com.vsl.CineWire.dtos.booking.BookSeatDTO;
import com.vsl.CineWire.dtos.booking.BookingRequestDTO;
import com.vsl.CineWire.services.BookingService;
import lombok.RequiredArgsConstructor;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.util.List;

@RestController
@RequestMapping("/api/bookings")
@RequiredArgsConstructor
public class BookingApiController {

    private final BookingService bookingService;

    @GetMapping("/taken-seats/{screeningId}")
    public ResponseEntity<List<BookSeatDTO>> getTakenSeats(@PathVariable Long screeningId) {
        return ResponseEntity.ok(bookingService.getTakenSeats(screeningId));
    }

    @PostMapping("/create")
    public ResponseEntity<?> createBooking(@RequestBody BookingRequestDTO request) {
        try {
            bookingService.createBooking(request);
            return ResponseEntity.ok().body("{\"message\": \"Booking successful\"}");
        } catch (Exception e) {
            return ResponseEntity.badRequest().body("{\"error\": \"" + e.getMessage() + "\"}");
        }
    }
}
