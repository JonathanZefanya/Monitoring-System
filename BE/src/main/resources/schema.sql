-- SQL Manual untuk tabel 'ma' (Inventaris)
CREATE TABLE IF NOT EXISTS ma (
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
    pc_name VARCHAR(255) NOT NULL UNIQUE,
    desk_number VARCHAR(255),
    processor VARCHAR(255),
    ram_size VARCHAR(255),
    status VARCHAR(50) DEFAULT 'ACTIVE',
    last_ping DATETIME(6),
    ip_address VARCHAR(255)
);

-- SQL Manual untuk Maintenance Logs (jika dibutuhkan relasi)
CREATE TABLE IF NOT EXISTS maintenance_logs (
    id BIGINT AUTO_INCREMENT PRIMARY KEY,
    computer_id BIGINT NOT NULL,
    issue_description VARCHAR(255) NOT NULL,
    status VARCHAR(255),
    reported_at DATETIME(6),
    resolved_at DATETIME(6),
    technician_name VARCHAR(255),
    CONSTRAINT fk_computer FOREIGN KEY (computer_id) REFERENCES ma(id)
);
