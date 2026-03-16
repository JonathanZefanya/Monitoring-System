package com.example.demo.repository;

import com.example.demo.model.Computer;
import org.springframework.data.jpa.repository.JpaRepository;
import java.util.Optional;

public interface ComputerRepository extends JpaRepository<Computer, Long> {
    Optional<Computer> findByPcName(String pcName);
}
