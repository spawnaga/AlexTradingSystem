using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using AlexTradingSystem.Models;
using AlexTradingSystem.Services;

namespace AlexTradingSystem.ViewModels;

/// <summary>
/// LEARNING NOTE: OrderEntryViewModel manages order placement
///
/// Supports various order types:
/// - Market orders (execute immediately at current price)
/// - Limit orders (execute at specified price or better)
/// - Stop orders (trigger market order when price reaches stop)
/// - Stop-Limit (trigger limit order when price reaches stop)
///
/// Security types:
/// - STK (Stocks)
/// - OPT (Options)
/// - FUT (Futures)
/// </summary>
public partial class OrderEntryViewModel : ViewModelBase
{
    private readonly IBService _ibService;

    [ObservableProperty]
    private string _symbol = string.Empty;

    [ObservableProperty]
    private string _selectedSecurityType = "STK";

    [ObservableProperty]
    private string _selectedOrderType = "LMT";

    [ObservableProperty]
    private string _selectedAction = "BUY";

    [ObservableProperty]
    private int _quantity = 100;

    [ObservableProperty]
    private decimal _limitPrice;

    [ObservableProperty]
    private decimal _stopPrice;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private decimal _lastPrice;

    [ObservableProperty]
    private decimal _bidPrice;

    [ObservableProperty]
    private decimal _askPrice;

    // Dropdown options
    public string[] SecurityTypes { get; } = { "STK", "OPT", "FUT" };
    public string[] OrderTypes { get; } = { "MKT", "LMT", "STP", "STP LMT" };
    public string[] Actions { get; } = { "BUY", "SELL" };

    /// <summary>
    /// Open orders that haven't been filled yet
    /// </summary>
    public ObservableCollection<OrderInfo> OpenOrders { get; } = new();

    public OrderEntryViewModel()
    {
        _ibService = App.Services.GetRequiredService<IBService>();

        // Subscribe to order status updates
        _ibService.OrderStatusReceived += OnOrderStatusReceived;
        _ibService.TickPriceReceived += OnTickPriceReceived;

        // Request open orders if connected
        if (_ibService.IsConnected)
        {
            _ibService.RequestOpenOrders();
        }
    }

    /// <summary>
    /// Submit the order to Interactive Brokers
    /// </summary>
    [RelayCommand]
    private void SubmitOrder()
    {
        if (string.IsNullOrWhiteSpace(Symbol))
        {
            StatusMessage = "Please enter a symbol";
            return;
        }

        if (Quantity <= 0)
        {
            StatusMessage = "Quantity must be greater than 0";
            return;
        }

        // Validate limit price for limit orders
        if ((SelectedOrderType == "LMT" || SelectedOrderType == "STP LMT") && LimitPrice <= 0)
        {
            StatusMessage = "Please enter a limit price";
            return;
        }

        // Validate stop price for stop orders
        if ((SelectedOrderType == "STP" || SelectedOrderType == "STP LMT") && StopPrice <= 0)
        {
            StatusMessage = "Please enter a stop price";
            return;
        }

        if (!_ibService.IsConnected)
        {
            StatusMessage = "Not connected to IB. Please connect first.";
            return;
        }

        // Create and submit the order
        var order = new OrderRequest
        {
            Symbol = Symbol.ToUpper(),
            SecType = SelectedSecurityType,
            Action = SelectedAction,
            OrderType = SelectedOrderType,
            Quantity = Quantity,
            LimitPrice = LimitPrice,
            StopPrice = StopPrice
        };

        _ibService.PlaceOrder(order);
        StatusMessage = $"Order submitted: {SelectedAction} {Quantity} {Symbol}";
    }

    /// <summary>
    /// Cancel a specific order
    /// </summary>
    [RelayCommand]
    private void CancelOrder(OrderInfo? order)
    {
        if (order == null) return;

        _ibService.CancelOrder(order.OrderId);
        StatusMessage = $"Cancel requested for order {order.OrderId}";
    }

    /// <summary>
    /// Cancel all open orders
    /// </summary>
    [RelayCommand]
    private void CancelAllOrders()
    {
        _ibService.CancelAllOrders();
        StatusMessage = "Cancel all orders requested";
    }

    /// <summary>
    /// Get quote for the entered symbol
    /// </summary>
    [RelayCommand]
    private void GetQuote()
    {
        if (string.IsNullOrWhiteSpace(Symbol)) return;

        if (!_ibService.IsConnected)
        {
            StatusMessage = "Not connected to IB";
            return;
        }

        _ibService.RequestMarketData(Symbol.ToUpper());
        StatusMessage = $"Requesting quote for {Symbol.ToUpper()}...";
    }

    private void OnOrderStatusReceived(object? sender, OrderStatusEventArgs e)
    {
        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            // Find existing order or create new
            var existing = OpenOrders.FirstOrDefault(o => o.OrderId == e.OrderId);

            if (existing != null)
            {
                existing.Status = e.Status;
                existing.Filled = e.Filled;
                existing.Remaining = e.Remaining;
                existing.AvgFillPrice = e.AvgFillPrice;

                // Remove filled or cancelled orders
                if (e.Status is "Filled" or "Cancelled")
                {
                    OpenOrders.Remove(existing);
                }
            }
            else if (e.Status is not "Filled" and not "Cancelled")
            {
                OpenOrders.Add(new OrderInfo
                {
                    OrderId = e.OrderId,
                    Status = e.Status,
                    Filled = e.Filled,
                    Remaining = e.Remaining
                });
            }
        });
    }

    private void OnTickPriceReceived(object? sender, TickPriceEventArgs e)
    {
        if (e.Symbol != Symbol?.ToUpper()) return;

        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            switch (e.TickType)
            {
                case TickType.Last:
                    LastPrice = e.Price;
                    break;
                case TickType.Bid:
                    BidPrice = e.Price;
                    break;
                case TickType.Ask:
                    AskPrice = e.Price;
                    break;
            }
        });
    }
}
