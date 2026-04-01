using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using AlexTradingSystem.Models;
using AlexTradingSystem.Services;

namespace AlexTradingSystem.ViewModels;

/// <summary>
/// LEARNING NOTE: PositionsViewModel manages the positions view
///
/// Shows all current positions with:
/// - Symbol and quantity
/// - Average cost and current price
/// - Unrealized P&L
/// - Market value
///
/// Key trading concepts:
/// - Position: Your ownership of a security (shares held)
/// - Average Cost: Total cost divided by shares owned
/// - Unrealized P&L: Profit/loss if you closed position now
/// - Market Value: Current price × quantity
/// </summary>
public partial class PositionsViewModel : ViewModelBase
{
    private readonly IBService _ibService;

    /// <summary>
    /// Collection of all positions in the account
    /// </summary>
    public ObservableCollection<PositionInfo> Positions { get; } = new();

    [ObservableProperty]
    private decimal _totalUnrealizedPnL;

    [ObservableProperty]
    private decimal _totalMarketValue;

    [ObservableProperty]
    private PositionInfo? _selectedPosition;

    public PositionsViewModel()
    {
        _ibService = App.Services.GetRequiredService<IBService>();

        // Subscribe to position updates
        _ibService.PositionReceived += OnPositionReceived;
        _ibService.TickPriceReceived += OnTickPriceReceived;

        // Request positions if connected
        if (_ibService.IsConnected)
        {
            RefreshPositions();
        }

        _ibService.ConnectionStatusChanged += (_, connected) =>
        {
            if (connected) RefreshPositions();
        };
    }

    [RelayCommand]
    private void RefreshPositions()
    {
        Positions.Clear();
        _ibService.RequestPositions();
    }

    /// <summary>
    /// Close the selected position (market order)
    /// </summary>
    [RelayCommand]
    private void ClosePosition()
    {
        if (SelectedPosition == null) return;

        var action = SelectedPosition.Quantity > 0 ? "SELL" : "BUY";
        var quantity = Math.Abs(SelectedPosition.Quantity);

        var order = new OrderRequest
        {
            Symbol = SelectedPosition.Symbol,
            SecType = SelectedPosition.SecType,
            Action = action,
            OrderType = "MKT",
            Quantity = (int)quantity
        };

        _ibService.PlaceOrder(order);
    }

    /// <summary>
    /// Close all positions (use with caution!)
    /// </summary>
    [RelayCommand]
    private void CloseAllPositions()
    {
        foreach (var position in Positions)
        {
            var action = position.Quantity > 0 ? "SELL" : "BUY";
            var quantity = Math.Abs(position.Quantity);

            var order = new OrderRequest
            {
                Symbol = position.Symbol,
                SecType = position.SecType,
                Action = action,
                OrderType = "MKT",
                Quantity = (int)quantity
            };

            _ibService.PlaceOrder(order);
        }
    }

    private void OnPositionReceived(object? sender, PositionEventArgs e)
    {
        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            var existing = Positions.FirstOrDefault(p =>
                p.Symbol == e.Symbol && p.SecType == e.SecType);

            if (existing != null)
            {
                existing.Quantity = e.Quantity;
                existing.AvgCost = e.AvgCost;
                existing.MarketValue = e.MarketValue;
                existing.UnrealizedPnL = e.UnrealizedPnL;
            }
            else if (e.Quantity != 0)
            {
                Positions.Add(new PositionInfo
                {
                    Symbol = e.Symbol,
                    SecType = e.SecType,
                    Quantity = e.Quantity,
                    AvgCost = e.AvgCost,
                    MarketValue = e.MarketValue,
                    UnrealizedPnL = e.UnrealizedPnL
                });

                // Request market data for the position
                _ibService.RequestMarketData(e.Symbol);
            }

            UpdateTotals();
        });
    }

    private void OnTickPriceReceived(object? sender, TickPriceEventArgs e)
    {
        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            var position = Positions.FirstOrDefault(p => p.Symbol == e.Symbol);
            if (position != null && e.TickType == TickType.Last)
            {
                position.LastPrice = e.Price;
                position.MarketValue = position.Quantity * e.Price;
                position.UnrealizedPnL = (e.Price - position.AvgCost) * position.Quantity;
                UpdateTotals();
            }
        });
    }

    private void UpdateTotals()
    {
        TotalUnrealizedPnL = Positions.Sum(p => p.UnrealizedPnL);
        TotalMarketValue = Positions.Sum(p => p.MarketValue);
    }
}
