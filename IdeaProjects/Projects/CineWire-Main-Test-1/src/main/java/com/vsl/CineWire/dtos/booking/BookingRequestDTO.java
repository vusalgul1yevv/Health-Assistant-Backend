package com.vsl.CineWire.dtos.booking;

import lombok.Data;
import java.util.List;

@Data
public class BookingRequestDTO {
    private Long screeningId;
    private List<BookSeatDTO> seats;
    private String guestName; // Optional for now
    private String guestEmail; // Optional for now
}
