package com.vsl.CineWire.services.impl;

import com.vsl.CineWire.dtos.booking.BookSeatDTO;
import com.vsl.CineWire.dtos.booking.BookingRequestDTO;
import com.vsl.CineWire.entities.Screening;
import com.vsl.CineWire.entities.Ticket;
import com.vsl.CineWire.repositories.ScreeningRepository;
import com.vsl.CineWire.repositories.TicketRepository;
import com.vsl.CineWire.services.BookingService;
import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;
import java.util.stream.Collectors;

@Service
@RequiredArgsConstructor
public class BookingServiceImpl implements BookingService {

    private final TicketRepository ticketRepository;
    private final ScreeningRepository screeningRepository;

    @Override
    @Transactional(readOnly = true)
    public List<BookSeatDTO> getTakenSeats(Long screeningId) {
        List<Ticket> tickets = ticketRepository.findAllByScreeningId(screeningId);
        return tickets.stream()
                .map(t -> {
                    BookSeatDTO dto = new BookSeatDTO();
                    dto.setRow(t.getSeatRow());
                    dto.setSeat(t.getSeatNumber());
                    // We don't necessarily need type for 'taken' status, but we can set it if
                    // needed
                    return dto;
                })
                .collect(Collectors.toList());
    }

    @Override
    @Transactional
    public List<Ticket> createBooking(BookingRequestDTO request) {
        Screening screening = screeningRepository.findById(request.getScreeningId())
                .orElseThrow(() -> new RuntimeException("Screening not found"));

        List<Ticket> newTickets = request.getSeats().stream().map(seatDto -> {
            // Check if already taken (double check)
            // Ideally we should lock or check existence here for concurrency safety

            Ticket ticket = new Ticket();
            ticket.setScreening(screening);
            ticket.setSeatRow(seatDto.getRow());
            ticket.setSeatNumber(seatDto.getSeat());
            ticket.setPurchaseTime(LocalDateTime.now());
            ticket.setStatus("CONFIRMED");

            // Determine price
            boolean isVip = "vip".equalsIgnoreCase(seatDto.getType());
            BigDecimal price = isVip && screening.getBasePriceVip() != null
                    ? screening.getBasePriceVip()
                    : screening.getBasePriceStandard();
            ticket.setPrice(price);

            // Set user if logged in (passed in request or security context) - omitting for
            // guest simplicity now
            return ticket;
        }).collect(Collectors.toList());

        return ticketRepository.saveAll(newTickets);
    }
}
