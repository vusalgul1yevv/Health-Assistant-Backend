package com.vsl.CineWire.controllers.dashboard;

import lombok.RequiredArgsConstructor;
import org.springframework.stereotype.Controller;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;

@Controller
@RequiredArgsConstructor
@RequestMapping({"/admin", "/dashboard"})
public class AdminController {
    @GetMapping("/")
    public String dashboard(){
        return "dashboard/index";
    }
}
