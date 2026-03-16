using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AdminDashboard.ViewModels;

public class Computer
{
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("pcName")]
    public string PcName { get; set; } = string.Empty;

    [JsonPropertyName("deskNumber")]
    public string DeskNumber { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = "ACTIVE";

    [JsonPropertyName("lastPing")]
    public DateTime? LastPing { get; set; }

    [JsonPropertyName("ipAddress")]
    public string IpAddress { get; set; } = string.Empty;

    [JsonPropertyName("currentActivity")]
    public string CurrentActivity { get; set; } = "-";

    // Helper property untuk UI
    [JsonIgnore]
    public bool IsOnline => LastPing.HasValue && (DateTime.Now - LastPing.Value).TotalMinutes < 2;

    [JsonIgnore]
    public string StatusColor => IsOnline ? "Green" : "Red";
    
    [JsonIgnore] 
    public string StatusText => IsOnline ? "Online" : "Offline";
}

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly HttpClient _httpClient;
    
    [ObservableProperty]
    private ObservableCollection<Computer> _computers = new();

    [ObservableProperty]
    private string _statusMessage = "Ready";

    [ObservableProperty]
    private string _appName = "Lab Monitoring System";

    [ObservableProperty]
    private string _institutionName = "Institut Teknologi Indonesia";

    [ObservableProperty]
    private bool _isSettingsOpen = false;

    [ObservableProperty]
    private string _tempAppName = "";

    [ObservableProperty]
    private string _tempInstitutionName = "";

    public MainWindowViewModel()
    {
        _httpClient = new HttpClient();
        // Memulai polling data setiap 5 detik
        _ = PollDataAsync();
        LoadSettings();
    }

    private async Task PollDataAsync()
    {
        var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
        while (await timer.WaitForNextTickAsync())
        {
            await LoadComputersCommand.ExecuteAsync(null);
        }
    }

    private async void LoadSettings()
    {
        try
        {
            var response = await _httpClient.GetStringAsync("http://localhost:8081/api/settings");
            var settings = JsonSerializer.Deserialize<Dictionary<string, string>>(response);
            if (settings != null)
            {
                if (settings.ContainsKey("app_name")) AppName = settings["app_name"];
                if (settings.ContainsKey("institution_name")) InstitutionName = settings["institution_name"];
            }
        }
        catch (Exception ex)
        {
            // Fail silently or log
            System.Diagnostics.Debug.WriteLine($"Failed to load settings: {ex.Message}");
        }
    }

    [RelayCommand]
    private void OpenSettings()
    {
        TempAppName = AppName;
        TempInstitutionName = InstitutionName;
        IsSettingsOpen = true;
    }

    [RelayCommand]
    private void CloseSettings()
    {
        IsSettingsOpen = false;
    }

    [RelayCommand]
    private async Task SaveSettings()
    {
        try 
        {
            var settings = new Dictionary<string, string>
            {
                { "app_name", TempAppName },
                { "institution_name", TempInstitutionName }
            };

            var json = JsonSerializer.Serialize(settings);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync("http://localhost:8081/api/settings", content);
            
            if (response.IsSuccessStatusCode)
            {
                AppName = TempAppName;
                InstitutionName = TempInstitutionName;
                IsSettingsOpen = false;
                StatusMessage = "Settings saved successfully";
            }
            else
            {
                StatusMessage = "Failed to save settings";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error saving settings: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task ClearHistory(string days)
    {
        try
        {
            StatusMessage = "Clearing logs...";
            HttpResponseMessage response;
            
            if (days == "all")
            {
                response = await _httpClient.DeleteAsync("http://localhost:8081/api/activities/clear");
            }
            else
            {
                response = await _httpClient.DeleteAsync($"http://localhost:8081/api/activities/olderThan/{days}");
            }

            if (response.IsSuccessStatusCode)
            {
                var msg = await response.Content.ReadAsStringAsync();
                StatusMessage = "Logs cleared: " + msg;
            }
            else
            {
                StatusMessage = "Failed to clear logs";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
    }


    [RelayCommand]
    private async Task LoadComputers()
    {
        try
        {
            var response = await _httpClient.GetStringAsync("http://localhost:8081/api/computers");
            var items = JsonSerializer.Deserialize<List<Computer>>(response);
            
            if (items != null)
            {
                Computers.Clear();
                foreach (var item in items)
                {
                    Computers.Add(item);
                }
                StatusMessage = $"Updated at {DateTime.Now:HH:mm:ss}";
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
    }
}
