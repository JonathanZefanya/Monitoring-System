# Lab Monitoring System & Inventory Management

Sistem Manajemen Aset dan Monitoring Lab Komputer berbasis **Java Spring Boot** (Backend) dan **.NET Avalonia UI** (Frontend Admin). Sistem ini memungkinkan administrator untuk memantau status komputer secara real-time, melihat aktivitas layar pengguna, serta mengelola inventaris lab.

## 🚀 Fitur Utama

### 1. 🖥️ Real-time Monitoring
- **Status Online/Offline**: Deteksi otomatis status komputer klien.
- **Activity Spy**: Admin dapat melihat judul jendela aplikasi yang sedang dibuka oleh pengguna secara real-time.
- **Identitas PC**: Menampilkan Nama PC, IP Address, dan Nomor Meja.

### 2. ⚙️ Admin Dashboard (Avalonia UI)
- **Modern UI**: Antarmuka desktop yang responsif dan informatif.
- **Dynamic Branding**: Nama aplikasi dan institusi dapat diubah langsung melalui menu **Settings** tanpa coding ulang.
- **Maintenance Tools**: Fitur untuk membersihkan log aktivitas lama (Activity Logs) guna menghemat database.

### 3. 🔍 Client Service (Worker Service)
- **Background Service**: Berjalan di latar belakang pada setiap PC klien.
- **Auto-Discovery**: Mengirim detak jantung (ping) ke server secara berkala.
- **Window Sniffer**: Mengambil judul aplikasi aktif dan mengirimkannya ke server untuk dipantau admin.

---

## 🛠️ Teknologi yang Digunakan

### Backend (Server)
- **Language**: Java 21
- **Framework**: Spring Boot 3.x
- **Database**: MySQL 8.0
- **Tools**: Maven

### Frontend (Admin Desktop App)
- **Language**: C# (.NET 10)
- **Framework**: Avalonia UI (Cross-platform Desktop)
- **Pattern**: MVVM (Model-View-ViewModel)

### Client (PC Lab)
- **Type**: .NET Worker Service
- **Native Interop**: P/Invoke `user32.dll` (untuk mengambil window title)

---

## 📦 Cara Instalasi & Menjalankan

### Prasyarat
- Java JDK 21+
- .NET SDK 10.0 (Preview/Latest)
- MySQL Server

### 1. Setup Database
Pastikan MySQL sudah berjalan dan buat database bernama `ma`.
```sql
CREATE DATABASE ma;
```
Konfigurasi koneksi ada di `BE/src/main/resources/application.properties`.

### 2. Menjalankan Backend
```powershell
cd BE
.\mvnw spring-boot:run
```
Server akan berjalan di `http://localhost:8081`.

### 3. Menjalankan Admin Dashboard
```powershell
cd AdminDashboard
dotnet run
```

### 4. Menjalankan Client Service (Simulasi)
Untuk simulasi PC Client, jalankan service ini di terminal terpisah.
```powershell
cd LabClientService
dotnet run
```

---

## 📝 API Endpoints

### Computers
- `GET /api/computers` : Get list semua komputer & statusnya.
- `POST /api/computers` : Registrasi/Update komputer dari Client.

### Activities
- `POST /api/activities/report` : Client mengirim data aktivitas.
- `GET /api/activities/{computerId}` : Lihat riwayat aktivitas PC tertentu.
- `DELETE /api/activities/olderThan/{days}` : Hapus log lama.

### Settings
- `GET /api/settings` : Ambil konfigurasi nama aplikasi.
- `POST /api/settings` : Simpan konfigurasi baru.

---

## 🔒 Maintenance
Masuk ke menu **Settings** (ikon ⚙️) di dashboard admin untuk:
1. Mengubah Nama Aplikasi & Institusi.
2. Menghapus Log Aktivitas yang sudah > 7 hari.