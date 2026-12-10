using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows;

namespace RentManager.Desktop;

public partial class MainWindow : Window
{
    private readonly HttpClient _httpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(8)
    };

    public MainWindow()
    {
        InitializeComponent();
        ApiAddressTextBox.Text = ReadApiAddress();
    }

    private static string ReadApiAddress()
    {
        var settingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(settingsPath))
        {
            return "https://localhost:7001";
        }

        try
        {
            using var document = JsonDocument.Parse(File.ReadAllText(settingsPath));
            return document.RootElement
                .GetProperty("Api")
                .GetProperty("BaseUrl")
                .GetString() ?? "https://localhost:7001";
        }
        catch (Exception)
        {
            return "https://localhost:7001";
        }
    }

    private async void TestConnectionButton_Click(object sender, RoutedEventArgs e)
    {
        if (!Uri.TryCreate(ApiAddressTextBox.Text.Trim(), UriKind.Absolute, out var baseUri)
            || (baseUri.Scheme != Uri.UriSchemeHttps && baseUri.Scheme != Uri.UriSchemeHttp))
        {
            ConnectionStatusText.Text = "Invalid API address";
            ConnectionDetailsText.Text = "Enter a complete address, for example https://rent-server:7001.";
            return;
        }

        TestConnectionButton.IsEnabled = false;
        ConnectionStatusText.Text = "Checking server...";
        ConnectionDetailsText.Text = baseUri.ToString();

        try
        {
            var healthUri = new Uri(baseUri.ToString().TrimEnd('/') + "/health");
            using var response = await _httpClient.GetAsync(healthUri);
            var body = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            var apiStatus = root.TryGetProperty("status", out var status)
                ? status.GetString() : "unknown";
            var databaseStatus = root.TryGetProperty("database", out var database)
                ? database.GetString() : "not-reported";

            if (response.IsSuccessStatusCode && apiStatus == "healthy")
            {
                ConnectionStatusText.Text = "Connected — API and database are healthy";
                ConnectionDetailsText.Text = $"Server: {baseUri.Host} · Database: {databaseStatus}";
            }
            else
            {
                ConnectionStatusText.Text = "API reached, but database is not ready";
                ConnectionDetailsText.Text = root.TryGetProperty("message", out var message)
                    ? message.GetString() ?? "Check the server configuration."
                    : $"API status: {apiStatus}; database: {databaseStatus}.";
            }
        }
        catch (TaskCanceledException)
        {
            ConnectionStatusText.Text = "Connection timed out";
            ConnectionDetailsText.Text = "Check the API address, server status and network/firewall settings.";
        }
        catch (HttpRequestException ex)
        {
            ConnectionStatusText.Text = "Could not reach the server";
            ConnectionDetailsText.Text = ex.Message;
        }
        catch (JsonException)
        {
            ConnectionStatusText.Text = "Unexpected server response";
            ConnectionDetailsText.Text = "The address responded, but did not return the expected health-check JSON.";
        }
        finally
        {
            TestConnectionButton.IsEnabled = true;
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        _httpClient.Dispose();
        base.OnClosed(e);
    }
}
