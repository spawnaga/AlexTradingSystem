namespace AlexTradingSystem.Models;

/// <summary>
/// LEARNING NOTE: Event Args classes carry data from events to handlers
///
/// In C#, when you raise an event, you can pass data along with it.
/// By convention, event data classes inherit from EventArgs and are named
/// with an "EventArgs" suffix.
/// </summary>

/// <summary>
/// Account summary data from IB
/// </summary>
public class AccountSummaryEventArgs : EventArgs
{
    public string AccountId { get; set; } = string.Empty;
    public string Tag { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
}

/// <summary>
/// Real-time price tick data
/// </summary>
public class TickPriceEventArgs : EventArgs
{
    public string Symbol { get; set; } = string.Empty;
    public TickType TickType { get; set; }
    public decimal Price { get; set; }
}

/// <summary>
/// Position data from IB
/// </summary>
public class PositionEventArgs : EventArgs
{
    public string Symbol { get; set; } = string.Empty;
    public string SecType { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal AvgCost { get; set; }
    public decimal MarketValue { get; set; }
    public decimal UnrealizedPnL { get; set; }
}

/// <summary>
/// Order status update from IB
/// </summary>
public class OrderStatusEventArgs : EventArgs
{
    public int OrderId { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Filled { get; set; }
    public decimal Remaining { get; set; }
    public decimal AvgFillPrice { get; set; }
}

/// <summary>
/// Historical bar data from IB
/// </summary>
public class HistoricalDataEventArgs : EventArgs
{
    public string Symbol { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public decimal Open { get; set; }
    public decimal High { get; set; }
    public decimal Low { get; set; }
    public decimal Close { get; set; }
    public decimal Volume { get; set; }
}

/// <summary>
/// Types of price ticks
/// </summary>
public enum TickType
{
    Unknown,
    Bid,
    Ask,
    Last
}
