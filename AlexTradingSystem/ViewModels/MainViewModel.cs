using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using AlexTradingSystem.Services;

namespace AlexTradingSystem.ViewModels;

/// <summary>
/// LEARNING NOTE: MainViewModel controls the main window
///
/// Responsibilities:
/// - Navigation between views (Dashboard, Chart, Orders, etc.)
/// - IB connection status display
/// - Connect/Disconnect button logic
///
/// Key concepts:
/// 1. [ObservableProperty] - Auto-generates property with change notification
/// 2. [RelayCommand] - Auto-generates ICommand from a method
/// 3. partial class - Required for source generators to add code
/// </summary>
public partial class MainViewModel : ViewModelBase
{
    private readonly IBService _ibService;

    /// <summary>
    /// The currently displayed ViewModel in the main content area.
    /// When this changes, the UI automatically shows the corresponding View.
    /// </summary>
    [ObservableProperty]
    private ViewModelBase? _currentViewModel;

    /// <summary>
    /// Connection status text shown in the sidebar
    /// </summary>
    [ObservableProperty]
    private string _connectionStatus = "Disconnected";

    /// <summary>
    /// Color of the connection status indicator
    /// </summary>
    [ObservableProperty]
    private Brush _connectionStatusColor = Brushes.Gray;

    /// <summary>
    /// Text for the connect/disconnect button
    /// </summary>
    [ObservableProperty]
    private string _connectButtonText = "Connect to IB";

    /// <summary>
    /// Error message to display to user
    /// </summary>
    [ObservableProperty]
    private string _errorMessage = string.Empty;

    /// <summary>
    /// Whether to show error message
    /// </summary>
    [ObservableProperty]
    private bool _showError;

    public MainViewModel()
    {
        // Get the IB service from dependency injection
        _ibService = App.Services.GetRequiredService<IBService>();

        // Subscribe to connection status changes
        _ibService.ConnectionStatusChanged += OnConnectionStatusChanged;
        _ibService.ConnectionError += OnConnectionError;

        // Start with the Dashboard view
        CurrentViewModel = App.Services.GetRequiredService<DashboardViewModel>();
    }

    /// <summary>
    /// LEARNING NOTE: [RelayCommand] attribute auto-generates:
    /// - public IRelayCommand NavigateCommand { get; }
    /// - Wiring to call Navigate(string) when the command executes
    ///
    /// In XAML, we bind to NavigateCommand and pass parameters.
    /// </summary>
    [RelayCommand]
    private void Navigate(string destination)
    {
        // LEARNING NOTE: Switch expressions (C# 8+) are cleaner than switch statements
        CurrentViewModel = destination switch
        {
            "Dashboard" => App.Services.GetRequiredService<DashboardViewModel>(),
            "Chart" => App.Services.GetRequiredService<ChartViewModel>(),
            "OrderEntry" => App.Services.GetRequiredService<OrderEntryViewModel>(),
            "Positions" => App.Services.GetRequiredService<PositionsViewModel>(),
            "Account" => App.Services.GetRequiredService<AccountViewModel>(),
            _ => CurrentViewModel // Keep current if unknown destination
        };
    }

    /// <summary>
    /// Connect or disconnect from Interactive Brokers
    /// </summary>
    [RelayCommand]
    private async Task Connect()
    {
        if (_ibService.IsConnected)
        {
            _ibService.Disconnect();
        }
        else
        {
            // Try TWS first (port 7496), then Gateway (port 4001)
            ConnectionStatus = "Connecting...";
            ConnectionStatusColor = Brushes.Orange;

            bool connected = await _ibService.ConnectAsync();

            if (!connected)
            {
                ConnectionStatus = "Connection Failed";
                ConnectionStatusColor = Brushes.Red;
            }
        }
    }

    private void OnConnectionStatusChanged(object? sender, bool isConnected)
    {
        // LEARNING NOTE: This runs on a background thread from IB API
        // We need to update UI properties on the UI thread
        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            if (isConnected)
            {
                ConnectionStatus = "Connected";
                ConnectionStatusColor = Brushes.LimeGreen;
                ConnectButtonText = "Disconnect";
                ShowError = false;
            }
            else
            {
                ConnectionStatus = "Disconnected";
                ConnectionStatusColor = Brushes.Gray;
                ConnectButtonText = "Connect to IB";
            }
        });
    }

    private void OnConnectionError(object? sender, string error)
    {
        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            ErrorMessage = error;
            ShowError = true;
            ConnectionStatus = "Error";
            ConnectionStatusColor = Brushes.Red;
        });
    }

    [RelayCommand]
    private void DismissError()
    {
        ShowError = false;
    }
}
