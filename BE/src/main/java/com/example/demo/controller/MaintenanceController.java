package com.example.demo.controller;

import com.example.demo.model.Computer;
import com.example.demo.model.MaintenanceLog;
import com.example.demo.repository.ComputerRepository;
import com.example.demo.repository.MaintenanceLogRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.time.LocalDateTime;
import java.util.List;

@RestController
@RequestMapping("/api/maintenance")
@CrossOrigin(origins = "*")
public class MaintenanceController {

    @Autowired
    private MaintenanceLogRepository maintenanceLogRepository;

    @Autowired
    private ComputerRepository computerRepository;

    // Get all logs
    @GetMapping
    public List<MaintenanceLog> getAllLogs() {
        return maintenanceLogRepository.findAll();
    }

    // Report an issue
    @PostMapping("/report")
    public ResponseEntity<?> reportIssue(@RequestParam Long computerId, 
                                         @RequestParam String description, 
                                         @RequestParam String technician) {
        return computerRepository.findById(computerId).map(computer -> {
            MaintenanceLog log = new MaintenanceLog();
            log.setComputer(computer);
            log.setIssueDescription(description);
            log.setTechnicianName(technician);
            log.setStatus("PENDING");
            
            // Auto update computer status
            computer.setStatus(Computer.Status.MAINTENANCE);
            computerRepository.save(computer);
            
            return ResponseEntity.ok(maintenanceLogRepository.save(log));
        }).orElse(ResponseEntity.notFound().build());
    }

    // Resolve an issue
    @PostMapping("/{id}/resolve")
    public ResponseEntity<?> resolveIssue(@PathVariable Long id) {
        return maintenanceLogRepository.findById(id).map(log -> {
            log.setStatus("RESOLVED");
            log.setResolvedAt(LocalDateTime.now());
            
            // Update computer status back to ACTIVE if no other pending issues exist
            Computer computer = log.getComputer();
            computer.setStatus(Computer.Status.ACTIVE);
            computerRepository.save(computer);
            
            return ResponseEntity.ok(maintenanceLogRepository.save(log));
        }).orElse(ResponseEntity.notFound().build());
    }
}
