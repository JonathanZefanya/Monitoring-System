package com.example.demo.controller;

import com.example.demo.model.SystemSetting;
import com.example.demo.repository.SystemSettingRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import jakarta.annotation.PostConstruct;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

@RestController
@RequestMapping("/api/settings")
@CrossOrigin(origins = "*")
public class SettingsController {

    @Autowired
    private SystemSettingRepository repository;

    @PostConstruct
    public void init() {
        if (!repository.existsById("app_name")) {
            repository.save(new SystemSetting("app_name", "Lab Monitoring System"));
        }
        if (!repository.existsById("institution_name")) {
            repository.save(new SystemSetting("institution_name", "Institut Teknologi Indonesia"));
        }
    }

    @GetMapping
    public Map<String, String> getSettings() {
        List<SystemSetting> settings = repository.findAll();
        return settings.stream().collect(Collectors.toMap(SystemSetting::getKey, SystemSetting::getValue));
    }

    @PostMapping
    public void updateSettings(@RequestBody Map<String, String> newSettings) {
        newSettings.forEach((key, value) -> {
            repository.save(new SystemSetting(key, value));
        });
    }
}
