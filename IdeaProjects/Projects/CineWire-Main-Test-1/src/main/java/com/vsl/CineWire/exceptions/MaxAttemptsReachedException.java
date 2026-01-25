package com.vsl.CineWire.exceptions;

public class MaxAttemptsReachedException extends OtpException {
    public MaxAttemptsReachedException(String message) {
        super(message);
    }
}
