using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LabClientService;

// Model respons minimal dari server saat ping
public class ComputerResponse
{
    [JsonPropertyName("id")]
    public long Id { get; set; }
}

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly HttpClient _httpClient;
    private readonly string _pcName;
    private long? _computerId = null; // Menyimpan ID komputer setelah ping pertama berhasil
    private string _lastTitle = "";

    // --- Import User32.dll untuk akses Window ---
    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);
    // ---------------------------------------------

    public Worker(ILogger<Worker> logger)
    {
        _logger = logger;
        _httpClient = new HttpClient();
        _pcName = Environment.MachineName;
    }

    private string GetActiveWindowTitle()
    {
        const int nChars = 256;
        StringBuilder Buff = new StringBuilder(nChars);
        IntPtr handle = GetForegroundWindow();

        if (GetWindowText(handle, Buff, nChars) > 0)
        {
            return Buff.ToString();
        }
        return "Idle / Desktop";
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // 1. Loop Ping (Setiap 60 deti)
        _ = PingLoop(stoppingToken);

        // 2. Loop Aktivitas Monitor (Setiap 5 detik)
        await ActivityLoop(stoppingToken); 
    }

    private async Task PingLoop(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try {
                // Ping sekarang mengembalikan objek Computer agar kita bisa dapat ID-nya
                var url = $"http://localhost:8081/api/computers/ping?pcName={_pcName}";
                var response = await _httpClient.PostAsync(url, null, stoppingToken);

                if (response.IsSuccessStatusCode)
                {
                    // Coba ambil ID komputer dari response jika backend mengembalikannya (perlu update backend ping return type idealnya, 
                    // tapi untuk sekarang kita bisa ambil via GET /api/computers kalau mau presisi, 
                    // atau asumsi backend update logic PING return body).
                    // Untuk simplifikasi, kita asumsikan PING tetap void, dan kita GET ID di awal terpisah jika null.
                    
                    if (_computerId == null) {
                         // Cari ID komputer kita (Logic tambahan sederhana)
                         // Di real app, endpoint Ping sebaiknya return JSON Computer object.
                         // Kita akan coba ambil ID via endpoint khusus atau assume user flow.
                         // Agar cepat: Kita biarkan dulu, nanti ActivityLoop akan coba cari ID jika belum ada.
                    }
                    _logger.LogInformation("Ping sent.");
                }
            } catch (Exception ex) { _logger.LogError(ex, "Ping error"); }
            
            await Task.Delay(60000, stoppingToken);
        }
    }

    private async Task ActivityLoop(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Jika kita belum punya ID komputer, kita tidak bisa lapor aktivitas
                // Kita coba pancing server buat register dulu via ping (yang jalan di background)
                // Lalu kita coba ambil data self kita
                if (_computerId == null)
                {
                    // Hack: Ambil semua komputer, cari nama kita (Inefisien tapi mudah utk demo)
                    try {
                        var response = await _httpClient.GetStringAsync("http://localhost:8081/api/computers");
                        using var doc = JsonDocument.Parse(response);
                        foreach (var element in doc.RootElement.EnumerateArray())
                        {
                            if (element.GetProperty("pcName").GetString() == _pcName)
                            {
                                _computerId = element.GetProperty("id").GetInt64();
                                _logger.LogInformation($"Computer ID identified: {_computerId}");
                                break;
                            }
                        }
                    } catch { /* Ignore init errors */ }
                }

                if (_computerId != null)
                {
                    string currentTitle = GetActiveWindowTitle();
                    
                    // Hanya lapor jika ada perubahan aktivitas ATAU setiap 10 detik (heartbeat aktivitas)
                    if (currentTitle != _lastTitle || DateTime.Now.Second % 10 == 0) 
                    {
                        var reportUrl = $"http://localhost:8081/api/activities/report?computerId={_computerId}&windowTitle={Uri.EscapeDataString(currentTitle)}&processName=Unknown";
                        await _httpClient.PostAsync(reportUrl, null, stoppingToken);
                        
                        _lastTitle = currentTitle;
                        _logger.LogInformation($"Activity reported: {currentTitle}");
                    }
                }
            }
            catch (Exception ex)
            {
                 _logger.LogError(ex, "Activity report error");
            }

            await Task.Delay(2000, stoppingToken); // Cek setiap 2 detik (Real-time feel)
        }
    }
}
