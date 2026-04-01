using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using AlexTradingSystem.Models;
using AlexTradingSystem.Services;

namespace AlexTradingSystem.ViewModels;

/// <summary>
/// DashboardViewModel - Displays account summary and watchlist
///
/// REQUIRES: Connection to IB TWS or Gateway
/// All data comes from the live IB connection - no mock data.
/// </summary>
public partial class DashboardViewModel : ViewModelBase
{
    private readonly IBService _ibService;

    // Account information - populated from IB
    [ObservableProperty]
    private decimal _netLiquidation;

    [ObservableProperty]
    private decimal _buyingPower;

    [ObservableProperty]
    private decimal _totalCashValue;

    [ObservableProperty]
    private decimal _unrealizedPnL;

    [ObservableProperty]
    private decimal _realizedPnL;

    [ObservableProperty]
    private string _accountId = "Not Connected";

    [ObservableProperty]
    private bool _isConnected;

    [ObservableProperty]
    private string _statusMessage = "Connect to IB to see account data";

    /// <summary>
    /// Watchlist - user adds symbols to track
    /// </summary>
    public ObservableCollection<WatchlistItem> Watchlist { get; } = new();

    [ObservableProperty]
    private string _newSymbol = string.Empty;

    public DashboardViewModel()
    {
        _ibService = App.Services.GetRequiredService<IBService>();

        // Subscribe to IB events
        _ibService.ConnectionStatusChanged += OnConnectionStatusChanged;
        _ibService.AccountSummaryReceived += OnAccountSummaryReceived;
        _ibService.TickPriceReceived += OnTickPriceReceived;

        // Update connection status
        IsConnected = _ibService.IsConnected;
        if (IsConnected)
        {
            StatusMessage = "Connected - Loading data...";
            _ibService.RequestAccountSummary();
        }
    }

    private void OnConnectionStatusChanged(object? sender, bool connected)
    {
        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            IsConnected = connected;

            if (connected)
            {
                StatusMessage = "Connected - Loading data...";
                AccountId = "Loading...";

                // Request account data
                _ibService.RequestAccountSummary();

                // Request market data for watchlist items
                foreach (var item in Watchlist)
                {
                    _ibService.RequestMarketData(item.Symbol);
                }
            }
            else
            {
                StatusMessage = "Disconnected - Connect to IB to see account data";
                AccountId = "Not Connected";

                // Clear account data
                NetLiquidation = 0;
                BuyingPower = 0;
                TotalCashValue = 0;
                UnrealizedPnL = 0;
                RealizedPnL = 0;

                // Clear watchlist prices
                foreach (var item in Watchlist)
                {
                    item.LastPrice = 0;
                    item.Bid = 0;
                    item.Ask = 0;
                }
            }
        });
    }

    [RelayCommand]
    private void AddToWatchlist()
    {
        if (string.IsNullOrWhiteSpace(NewSymbol)) return;

        var symbol = NewSymbol.ToUpper().Trim();

        // Don't add duplicates
        if (Watchlist.Any(w => w.Symbol == symbol))
        {
            StatusMessage = $"{symbol} is already in watchlist";
            return;
        }

        var item = new WatchlistItem { Symbol = symbol, Name = symbol };
        Watchlist.Add(item);

        // Request market data if connected
        if (_ibService.IsConnected)
        {
            _ibService.RequestMarketData(symbol);
            StatusMessage = $"Added {symbol} - requesting market data...";
        }
        else
        {
            StatusMessage = $"Added {symbol} - connect to IB for live prices";
        }

        NewSymbol = string.Empty;
    }

    [RelayCommand]
    private void RemoveFromWatchlist(WatchlistItem? item)
    {
        if (item == null) return;

        // Cancel market data subscription
        if (_ibService.IsConnected)
        {
            _ibService.CancelMarketData(item.Symbol);
        }

        Watchlist.Remove(item);
        StatusMessage = $"Removed {item.Symbol} from watchlist";
    }

    [RelayCommand]
    private void RefreshData()
    {
        if (!_ibService.IsConnected)
        {
            StatusMessage = "Not connected to IB";
            return;
        }

        StatusMessage = "Refreshing data...";
        _ibService.RequestAccountSummary();

        foreach (var item in Watchlist)
        {
            _ibService.RequestMarketData(item.Symbol);
        }
    }

    private void OnAccountSummaryReceived(object? sender, AccountSummaryEventArgs e)
    {
        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            AccountId = e.AccountId;
            StatusMessage = $"Connected to account {e.AccountId}";

            switch (e.Tag)
            {
                case "NetLiquidation":
                    if (decimal.TryParse(e.Value, out var netLiq))
                        NetLiquidation = netLiq;
                    break;
                case "BuyingPower":
                    if (decimal.TryParse(e.Value, out var bp))
                        BuyingPower = bp;
                    break;
                case "TotalCashValue":
                    if (decimal.TryParse(e.Value, out var cash))
                        TotalCashValue = cash;
                    break;
                case "UnrealizedPnL":
                    if (decimal.TryParse(e.Value, out var upnl))
                        UnrealizedPnL = upnl;
                    break;
                case "RealizedPnL":
                    if (decimal.TryParse(e.Value, out var rpnl))
                        RealizedPnL = rpnl;
                    break;
            }
        });
    }

    private void OnTickPriceReceived(object? sender, TickPriceEventArgs e)
    {
        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            var item = Watchlist.FirstOrDefault(w => w.Symbol == e.Symbol);
            if (item == null) return;

            switch (e.TickType)
            {
                case TickType.Last:
                    item.LastPrice = e.Price;
                    break;
                case TickType.Bid:
                    item.Bid = e.Price;
                    break;
                case TickType.Ask:
                    item.Ask = e.Price;
                    break;
            }
        });
    }
}
