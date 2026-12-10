using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows;

namespace RentManager.Desktop;

public partial class MainWindow : Window
{
    private readonly HttpClient _httpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(12)
    };

    private string? _accessToken;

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

    private bool TryGetApiBaseUri(out Uri baseUri)
    {
        if (Uri.TryCreate(ApiAddressTextBox.Text.Trim(), UriKind.Absolute, out var parsed)
            && (parsed.Scheme == Uri.UriSchemeHttps || parsed.Scheme == Uri.UriSchemeHttp))
        {
            baseUri = new Uri(parsed.ToString().TrimEnd('/') + "/");
            return true;
        }

        baseUri = new Uri("https://localhost:7001/");
        return false;
    }

    private async void TestConnectionButton_Click(object sender, RoutedEventArgs e)
    {
        if (!TryGetApiBaseUri(out var baseUri))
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
            using var response = await _httpClient.GetAsync(new Uri(baseUri, "health"));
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
                ConnectionDetailsText.Text = $"API status: {apiStatus}; database: {databaseStatus}.";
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
            ConnectionDetailsText.Text = "The server did not return the expected health-check JSON.";
        }
        finally
        {
            TestConnectionButton.IsEnabled = true;
        }
    }

    private async void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        if (!TryGetApiBaseUri(out var baseUri))
        {
            LoginStatusText.Text = "Enter a valid API address first.";
            return;
        }

        var email = EmailTextBox.Text.Trim();
        var password = PasswordInput.Password;
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
        {
            LoginStatusText.Text = "Enter your email address and password.";
            return;
        }

        LoginButton.IsEnabled = false;
        LoginStatusText.Text = "Signing in...";

        try
        {
            using var response = await _httpClient.PostAsJsonAsync(
                new Uri(baseUri, "api/auth/login"),
                new { email, password });

            if (!response.IsSuccessStatusCode)
            {
                LoginStatusText.Text = response.StatusCode switch
                {
                    System.Net.HttpStatusCode.Unauthorized => "Sign-in failed. Check your details or ask the administrator if the account is locked.",
                    System.Net.HttpStatusCode.TooManyRequests => "Too many attempts. Wait one minute and try again.",
                    System.Net.HttpStatusCode.ServiceUnavailable => "Authentication is not ready. Ask the server administrator to check database setup.",
                    _ => $"Sign-in failed (HTTP {(int)response.StatusCode})."
                };
                return;
            }

            var login = await response.Content.ReadFromJsonAsync<LoginApiResponse>();
            if (login is null || string.IsNullOrWhiteSpace(login.AccessToken))
            {
                LoginStatusText.Text = "The server returned an invalid sign-in response.";
                return;
            }

            _accessToken = login.AccessToken;
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _accessToken);

            using var meResponse = await _httpClient.GetAsync(new Uri(baseUri, "api/auth/me"));
            if (!meResponse.IsSuccessStatusCode)
            {
                _accessToken = null;
                _httpClient.DefaultRequestHeaders.Authorization = null;
                LoginStatusText.Text = "The server could not verify your signed-in session. Please try again.";
                return;
            }

            var currentUser = await meResponse.Content.ReadFromJsonAsync<CurrentUserResponse>();
            var roleText = currentUser?.Roles is { Length: > 0 }
                ? string.Join(", ", currentUser.Roles)
                : "No role assigned";

            LoginStatusText.Text =
                $"Signed in as {currentUser?.DisplayName ?? login.DisplayName} ({login.Email}). Roles: {roleText}. Session expires at {login.ExpiresAtUtc.ToLocalTime():g}.";
            PasswordInput.Clear();
        }
        catch (TaskCanceledException)
        {
            LoginStatusText.Text = "The sign-in request timed out. Check the server and network.";
        }
        catch (HttpRequestException ex)
        {
            LoginStatusText.Text = $"Could not contact the API server: {ex.Message}";
        }
        catch (JsonException)
        {
            LoginStatusText.Text = "The server returned an unexpected response.";
        }
        finally
        {
            LoginButton.IsEnabled = true;
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        _accessToken = null;
        _httpClient.DefaultRequestHeaders.Authorization = null;
        _httpClient.Dispose();
        base.OnClosed(e);
    }

    private sealed record LoginApiResponse(
        string AccessToken,
        DateTime ExpiresAtUtc,
        string Email,
        string DisplayName,
        string[] Roles);

    private sealed record CurrentUserResponse(
        string? UserId,
        string? Email,
        string? DisplayName,
        string[] Roles);
}
