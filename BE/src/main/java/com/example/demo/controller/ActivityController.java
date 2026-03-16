package com.example.demo.controller;

import com.example.demo.model.ActivityLog;
import com.example.demo.model.Computer;
import com.example.demo.repository.ActivityLogRepository;
import com.example.demo.repository.ComputerRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.*;

import java.util.List;
import java.util.Optional;

@RestController
@RequestMapping("/api/activities")
@CrossOrigin(origins = "*")
public class ActivityController {

    @Autowired
    private ActivityLogRepository activityLogRepository;

    @Autowired
    private ComputerRepository computerRepository;

    // Report User Activity
    @PostMapping("/report")
    public ResponseEntity<?> reportActivity(@RequestParam Long computerId, 
                                            @RequestParam String windowTitle,
                                            @RequestParam String processName) {
        return computerRepository.findById(computerId).map(computer -> {
            ActivityLog log = new ActivityLog();
            log.setComputer(computer);
            log.setWindowTitle(windowTitle);
            log.setProcessName(processName);
            
            // Simpan log baru
            activityLogRepository.save(log);

            // Update status terakhir di tabel Computer agar tampil di Dashboard Utama
            computer.setCurrentActivity(windowTitle);
            computerRepository.save(computer);

            return ResponseEntity.ok().build();
        }).orElse(ResponseEntity.notFound().build());
    }

    // Get Activity History for a PC
    @GetMapping("/{computerId}")
    public List<ActivityLog> getComputerActivities(@PathVariable Long computerId) {
        return activityLogRepository.findByComputerIdOrderByTimestampDesc(computerId);
    }

    // Delete All Logs
    @DeleteMapping("/clear")
    public ResponseEntity<?> clearAllLogs() {
        activityLogRepository.deleteAll();
        return ResponseEntity.ok("All logs cleared successfully");
    }

    // Delete Logs Older Than X Days
    @DeleteMapping("/olderThan/{days}")
    public ResponseEntity<?> deleteLogsOlderThan(@PathVariable int days) {
        java.time.LocalDateTime cutoffDate = java.time.LocalDateTime.now().minusDays(days);
        // Assuming we add a method to repository or use custom query
        // Since ActivityLogRepository extends JpaRepository, we can't directly use deleteByTimestampBefore without defining it
        // Or we can fetch and delete
        List<ActivityLog> oldLogs = activityLogRepository.findByTimestampBefore(cutoffDate);
        activityLogRepository.deleteAll(oldLogs);
        return ResponseEntity.ok("Cleared " + oldLogs.size() + " logs older than " + days + " days");
    }
}
