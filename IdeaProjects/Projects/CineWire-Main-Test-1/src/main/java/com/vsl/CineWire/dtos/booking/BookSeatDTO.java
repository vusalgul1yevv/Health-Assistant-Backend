package com.vsl.CineWire.dtos.booking;

import lombok.Data;

@Data
public class BookSeatDTO {
    private String row;
    private Integer seat;
    private String type; // standard, vip
}
