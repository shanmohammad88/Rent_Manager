using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace RentManager.Desktop;

public partial class DashboardWindow : Window
{
    private readonly Uri _baseUri;
    private readonly HttpClient _http;
    private string _currentEndpoint = "api/rental/dashboard";

    private static readonly (string Label, string Endpoint)[] Modules =
    {
        ("Dashboard", "api/rental/dashboard"),
        ("Owners", "api/owners"),
        ("Buildings", "api/buildings"),
        ("Rental units", "api/units"),
        ("Lessees / tenants", "api/lessees"),
        ("Rental contracts", "api/rental/contracts"),
        ("Rent charges", "api/rental/charges"),
        ("Rent receipts", "api/rental/receipts"),
        ("Invoices", "api/rental/invoices"),
        ("Expenses", "api/operations/expenses"),
        ("Enquiries", "api/operations/inquiries"),
        ("Utility readings", "api/operations/utilities"),
        ("Maintenance", "api/operations/maintenance"),
        ("Outstanding report", "api/operations/reports/outstanding"),
        ("Audit history", "api/operations/audit-logs")
    };

    public DashboardWindow(Uri baseUri, HttpClient http)
    {
        InitializeComponent();
        _baseUri = baseUri;
        _http = http;
        foreach (var module in Modules)
        {
            var button = new Button
            {
                Content = module.Label, Tag = module.Endpoint,
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Margin = new Thickness(0, 2, 0, 2), Padding = new Thickness(12, 9, 8, 9),
                Background = Brushes.Transparent, Foreground = Brushes.White,
                BorderThickness = new Thickness(0), FontWeight = FontWeights.Normal
            };
            button.Click += ModuleButton_Click;
            NavigationPanel.Children.Add(button);
        }
        Loaded += async (_, _) => await LoadCurrentAsync();
    }

    private async void ModuleButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string endpoint } button) return;
        _currentEndpoint = endpoint;
        PageTitle.Text = button.Content?.ToString() ?? "Records";
        PageSubtitle.Text = "Central office database";
        await LoadCurrentAsync();
    }

    private async void RefreshButton_Click(object sender, RoutedEventArgs e) => await LoadCurrentAsync();

    private async Task LoadCurrentAsync()
    {
        RefreshButton.IsEnabled = false;
        try
        {
            using var response = await _http.GetAsync(new Uri(_baseUri, _currentEndpoint));
            if (!response.IsSuccessStatusCode)
            {
                PageSubtitle.Text = $"Could not load data (HTTP {(int)response.StatusCode}).";
                RecordsGrid.ItemsSource = null;
                return;
            }

            using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
            var root = document.RootElement;
            if (_currentEndpoint == "api/rental/dashboard")
            {
                MetricsPanel.Children.Clear();
                AddMetric("Active contracts", root, "activeContracts");
                AddMetric("Active units", root, "activeUnits");
                AddMetric("Outstanding rent", root, "outstandingRent");
                AddMetric("Overdue rent", root, "overdueRent");
                AddMetric("Collected this month", root, "receiptsThisMonth");
                RecordsGrid.ItemsSource = null;
                PageSubtitle.Text = $"As of {root.GetProperty("asOf").GetString()}";
            }
            else
            {
                MetricsPanel.Children.Clear();
                var rows = root.ValueKind == JsonValueKind.Array
                    ? root.EnumerateArray().Select(x => x.Clone()).ToList()
                    : new List<JsonElement> { root.Clone() };
                RecordsGrid.ItemsSource = rows.Select(ToDictionary).ToList();
                PageSubtitle.Text = $"{rows.Count} record(s) returned from the central server.";
            }
        }
        catch (Exception ex)
        {
            PageSubtitle.Text = $"Unable to load data: {ex.Message}";
        }
        finally
        {
            RefreshButton.IsEnabled = true;
        }
    }

    private void AddMetric(string title, JsonElement source, string property)
    {
        var value = source.TryGetProperty(property, out var item) ? item.ToString() : "—";
        var card = new Border { Background = Brushes.White, BorderBrush = new SolidColorBrush(Color.FromRgb(220,228,236)),
            BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(7), Padding = new Thickness(12), Margin = new Thickness(0,0,10,0) };
        var panel = new StackPanel();
        panel.Children.Add(new TextBlock { Text = title, Foreground = new SolidColorBrush(Color.FromRgb(91,108,124)), FontSize = 11 });
        panel.Children.Add(new TextBlock { Text = value, Foreground = new SolidColorBrush(Color.FromRgb(23,50,77)), FontSize = 21, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0,7,0,0) });
        card.Child = panel;
        MetricsPanel.Children.Add(card);
    }

    private static Dictionary<string, object?> ToDictionary(JsonElement element)
    {
        var row = new Dictionary<string, object?>();
        if (element.ValueKind != JsonValueKind.Object) { row["Value"] = element.ToString(); return row; }
        foreach (var property in element.EnumerateObject())
            row[property.Name] = property.Value.ValueKind switch
            {
                JsonValueKind.Null => null,
                JsonValueKind.True => true,
                JsonValueKind.False => false,
                JsonValueKind.Number when property.Value.TryGetDecimal(out var number) => number,
                JsonValueKind.Object or JsonValueKind.Array => property.Value.GetRawText(),
                _ => property.Value.ToString()
            };
        return row;
    }
}