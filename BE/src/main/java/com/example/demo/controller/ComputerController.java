package com.example.demo.controller;

import com.example.demo.model.Computer;
import com.example.demo.repository.ComputerRepository;
import jakarta.servlet.http.HttpServletRequest;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.List;
import java.util.Optional;

@RestController
@RequestMapping("/api/computers")
@CrossOrigin(origins = "*") // Allow access from .NET Client
public class ComputerController {

    @Autowired
    private ComputerRepository computerRepository;

    // Get All Computers (For Admin Dashboard)
    @GetMapping
    public List<Computer> getAllComputers() {
        return computerRepository.findAll();
    }

    // Register or Update Computer (Admin)
    @PostMapping
    public Computer saveComputer(@RequestBody Computer computer) {
        return computerRepository.save(computer);
    }

    // Ping Endpoint (For Client Background Service)
    @PostMapping("/ping")
    public ResponseEntity<?> ping(@RequestParam String pcName, HttpServletRequest request) {
        Optional<Computer> computerOpt = computerRepository.findByPcName(pcName);
        
        if (computerOpt.isPresent()) {
            Computer computer = computerOpt.get();
            computer.setLastPing(LocalDateTime.now());
            computer.setIpAddress(request.getRemoteAddr());
            computerRepository.save(computer);
            return ResponseEntity.ok().build();
        } else {
            // Auto-register logic if needed, or return not found
            Computer newComputer = new Computer();
            newComputer.setPcName(pcName);
            newComputer.setLastPing(LocalDateTime.now());
            newComputer.setIpAddress(request.getRemoteAddr());
            newComputer.setStatus(Computer.Status.ACTIVE);
            computerRepository.save(newComputer);
            return ResponseEntity.ok("Registered new PC");
        }
    }
}
