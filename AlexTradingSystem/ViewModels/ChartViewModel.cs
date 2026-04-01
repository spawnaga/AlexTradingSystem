using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using Microsoft.Extensions.DependencyInjection;
using SkiaSharp;
using AlexTradingSystem.Models;
using AlexTradingSystem.Services;

namespace AlexTradingSystem.ViewModels;

/// <summary>
/// LEARNING NOTE: ChartViewModel manages the price chart view
///
/// Uses LiveCharts2 for rendering candlestick charts.
/// LiveCharts2 uses SkiaSharp for high-performance rendering.
///
/// Key concepts:
/// - ISeries[] - Array of chart series (candlesticks, lines, etc.)
/// - Axis[] - X and Y axis configuration
/// - FinancialPoint - OHLC data point for candlesticks
/// </summary>
public partial class ChartViewModel : ViewModelBase
{
    private readonly IBService _ibService;
    private readonly ObservableCollection<FinancialPoint> _candleData = new();

    [ObservableProperty]
    private string _symbol = "SPY";

    [ObservableProperty]
    private string _selectedTimeFrame = "1 Day";

    public string[] TimeFrames { get; } = { "1 Min", "5 Min", "15 Min", "1 Hour", "1 Day" };

    /// <summary>
    /// LEARNING NOTE: ISeries[] is what LiveCharts uses to render data.
    /// CandlesticksSeries renders OHLC data as candlesticks.
    /// </summary>
    public ISeries[] Series { get; set; }

    /// <summary>
    /// X-Axis configuration (dates/times)
    /// </summary>
    public Axis[] XAxes { get; set; }

    /// <summary>
    /// Y-Axis configuration (prices)
    /// </summary>
    public Axis[] YAxes { get; set; }

    public ChartViewModel()
    {
        _ibService = App.Services.GetRequiredService<IBService>();

        // Initialize chart with candlestick series
        Series = new ISeries[]
        {
            new CandlesticksSeries<FinancialPoint>
            {
                Values = _candleData,
                // Green for up candles, Red for down candles
                UpFill = new SolidColorPaint(SKColors.LimeGreen),
                UpStroke = new SolidColorPaint(SKColors.LimeGreen) { StrokeThickness = 1 },
                DownFill = new SolidColorPaint(SKColors.Tomato),
                DownStroke = new SolidColorPaint(SKColors.Tomato) { StrokeThickness = 1 },
            }
        };

        // Configure X-Axis (time)
        XAxes = new Axis[]
        {
            new Axis
            {
                LabelsRotation = -45,
                LabelsPaint = new SolidColorPaint(SKColors.White),
                Labeler = value => new DateTime((long)value).ToString("MM/dd HH:mm"),
            }
        };

        // Configure Y-Axis (price)
        YAxes = new Axis[]
        {
            new Axis
            {
                LabelsPaint = new SolidColorPaint(SKColors.White),
                Labeler = value => value.ToString("C2"), // Currency format
                Position = LiveChartsCore.Measure.AxisPosition.End // Right side
            }
        };

        // Subscribe to historical data
        _ibService.HistoricalDataReceived += OnHistoricalDataReceived;

        // Load initial data if connected
        if (_ibService.IsConnected)
        {
            LoadChartData();
        }

        _ibService.ConnectionStatusChanged += (_, connected) =>
        {
            if (connected) LoadChartData();
        };
    }

    [RelayCommand]
    private void LoadChartData()
    {
        if (string.IsNullOrWhiteSpace(Symbol)) return;

        _candleData.Clear();

        // Convert timeframe to IB format
        string barSize = SelectedTimeFrame switch
        {
            "1 Min" => "1 min",
            "5 Min" => "5 mins",
            "15 Min" => "15 mins",
            "1 Hour" => "1 hour",
            "1 Day" => "1 day",
            _ => "1 day"
        };

        string duration = SelectedTimeFrame switch
        {
            "1 Min" => "1 D",
            "5 Min" => "2 D",
            "15 Min" => "5 D",
            "1 Hour" => "1 M",
            "1 Day" => "1 Y",
            _ => "1 Y"
        };

        _ibService.RequestHistoricalData(Symbol.ToUpper(), duration, barSize);
    }

    [RelayCommand]
    private void ChangeTimeFrame(string timeFrame)
    {
        SelectedTimeFrame = timeFrame;
        LoadChartData();
    }

    private void OnHistoricalDataReceived(object? sender, HistoricalDataEventArgs e)
    {
        if (e.Symbol != Symbol.ToUpper()) return;

        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            // Add the bar to our chart data
            // FinancialPoint constructor: (DateTime, High, Open, Close, Low)
            _candleData.Add(new FinancialPoint(
                e.Date,
                (double)e.High,
                (double)e.Open,
                (double)e.Close,
                (double)e.Low
            ));
        });
    }
}
