using CommunityToolkit.Mvvm.ComponentModel;

namespace AlexTradingSystem.Models;

/// <summary>
/// LEARNING NOTE: These are the data models for the trading system
///
/// Models represent the data structure of our application.
/// They are simple classes that hold data (properties).
///
/// Some inherit from ObservableObject so the UI can track changes.
/// This is useful for collections bound to DataGrids/ListViews.
/// </summary>

/// <summary>
/// Watchlist item with real-time quote data
/// </summary>
public partial class WatchlistItem : ObservableObject
{
    [ObservableProperty]
    private string _symbol = string.Empty;

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private decimal _lastPrice;

    [ObservableProperty]
    private decimal _bid;

    [ObservableProperty]
    private decimal _ask;

    [ObservableProperty]
    private decimal _change;

    [ObservableProperty]
    private decimal _changePercent;

    [ObservableProperty]
    private decimal _volume;
}

/// <summary>
/// Position information
/// </summary>
public partial class PositionInfo : ObservableObject
{
    [ObservableProperty]
    private string _symbol = string.Empty;

    [ObservableProperty]
    private string _secType = "STK";

    [ObservableProperty]
    private decimal _quantity;

    [ObservableProperty]
    private decimal _avgCost;

    [ObservableProperty]
    private decimal _lastPrice;

    [ObservableProperty]
    private decimal _marketValue;

    [ObservableProperty]
    private decimal _unrealizedPnL;

    [ObservableProperty]
    private decimal _realizedPnL;

    /// <summary>
    /// Calculated: Is this position profitable?
    /// </summary>
    public bool IsProfitable => UnrealizedPnL >= 0;

    /// <summary>
    /// Calculated: P&L as percentage of cost basis
    /// </summary>
    public decimal PnLPercent => AvgCost != 0
        ? (LastPrice - AvgCost) / AvgCost * 100
        : 0;
}

/// <summary>
/// Order information for display
/// </summary>
public partial class OrderInfo : ObservableObject
{
    [ObservableProperty]
    private int _orderId;

    [ObservableProperty]
    private string _symbol = string.Empty;

    [ObservableProperty]
    private string _action = string.Empty;

    [ObservableProperty]
    private string _orderType = string.Empty;

    [ObservableProperty]
    private int _quantity;

    [ObservableProperty]
    private decimal _limitPrice;

    [ObservableProperty]
    private string _status = string.Empty;

    [ObservableProperty]
    private decimal _filled;

    [ObservableProperty]
    private decimal _remaining;

    [ObservableProperty]
    private decimal _avgFillPrice;
}

/// <summary>
/// Order request to send to IB
/// </summary>
public class OrderRequest
{
    public string Symbol { get; set; } = string.Empty;
    public string SecType { get; set; } = "STK";
    public string Action { get; set; } = "BUY";
    public string OrderType { get; set; } = "LMT";
    public int Quantity { get; set; }
    public decimal LimitPrice { get; set; }
    public decimal StopPrice { get; set; }
}

/// <summary>
/// Account summary item for detailed view
/// </summary>
public partial class AccountSummaryItem : ObservableObject
{
    [ObservableProperty]
    private string _tag = string.Empty;

    [ObservableProperty]
    private string _value = string.Empty;

    [ObservableProperty]
    private string _currency = string.Empty;
}

/// <summary>
/// OHLCV bar data for charts
/// </summary>
public class BarData
{
    public DateTime DateTime { get; set; }
    public decimal Open { get; set; }
    public decimal High { get; set; }
    public decimal Low { get; set; }
    public decimal Close { get; set; }
    public decimal Volume { get; set; }
}
