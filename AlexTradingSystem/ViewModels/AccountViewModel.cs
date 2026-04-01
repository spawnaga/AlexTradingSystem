using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using AlexTradingSystem.Models;
using AlexTradingSystem.Services;

namespace AlexTradingSystem.ViewModels;

/// <summary>
/// LEARNING NOTE: AccountViewModel displays detailed account information
///
/// Key account metrics:
/// - Net Liquidation: Total account value if all positions closed
/// - Buying Power: How much you can use to buy securities
/// - Margin: Borrowed funds from broker
/// - P&L: Profit and Loss (realized = closed trades, unrealized = open)
///
/// IB Account Types:
/// - Individual, IRA, Margin, Cash accounts all have different rules
/// </summary>
public partial class AccountViewModel : ViewModelBase
{
    private readonly IBService _ibService;

    // Account identification
    [ObservableProperty]
    private string _accountId = "---";

    [ObservableProperty]
    private string _accountType = "---";

    // Core values
    [ObservableProperty]
    private decimal _netLiquidation;

    [ObservableProperty]
    private decimal _equityWithLoanValue;

    [ObservableProperty]
    private decimal _totalCashValue;

    [ObservableProperty]
    private decimal _settledCash;

    // Buying power and margin
    [ObservableProperty]
    private decimal _buyingPower;

    [ObservableProperty]
    private decimal _regTMargin;

    [ObservableProperty]
    private decimal _initialMargin;

    [ObservableProperty]
    private decimal _maintenanceMargin;

    [ObservableProperty]
    private decimal _excessLiquidity;

    // P&L
    [ObservableProperty]
    private decimal _unrealizedPnL;

    [ObservableProperty]
    private decimal _realizedPnL;

    // Stock/Option values
    [ObservableProperty]
    private decimal _grossPositionValue;

    [ObservableProperty]
    private decimal _stockMarketValue;

    [ObservableProperty]
    private decimal _optionMarketValue;

    [ObservableProperty]
    private decimal _futuresPnL;

    /// <summary>
    /// All account summary items for detailed view
    /// </summary>
    public ObservableCollection<AccountSummaryItem> AllSummaryItems { get; } = new();

    public AccountViewModel()
    {
        _ibService = App.Services.GetRequiredService<IBService>();

        // Subscribe to account updates
        _ibService.AccountSummaryReceived += OnAccountSummaryReceived;

        // Request account data if connected
        if (_ibService.IsConnected)
        {
            RefreshAccount();
        }

        _ibService.ConnectionStatusChanged += (_, connected) =>
        {
            if (connected) RefreshAccount();
        };
    }

    [RelayCommand]
    private void RefreshAccount()
    {
        AllSummaryItems.Clear();
        _ibService.RequestAccountSummary();
    }

    private void OnAccountSummaryReceived(object? sender, AccountSummaryEventArgs e)
    {
        System.Windows.Application.Current.Dispatcher.Invoke(() =>
        {
            AccountId = e.AccountId;

            // Update specific properties based on tag
            switch (e.Tag)
            {
                case "AccountType":
                    AccountType = e.Value;
                    break;
                case "NetLiquidation":
                    NetLiquidation = ParseDecimal(e.Value);
                    break;
                case "EquityWithLoanValue":
                    EquityWithLoanValue = ParseDecimal(e.Value);
                    break;
                case "TotalCashValue":
                    TotalCashValue = ParseDecimal(e.Value);
                    break;
                case "SettledCash":
                    SettledCash = ParseDecimal(e.Value);
                    break;
                case "BuyingPower":
                    BuyingPower = ParseDecimal(e.Value);
                    break;
                case "RegTMargin":
                    RegTMargin = ParseDecimal(e.Value);
                    break;
                case "InitMarginReq":
                    InitialMargin = ParseDecimal(e.Value);
                    break;
                case "MaintMarginReq":
                    MaintenanceMargin = ParseDecimal(e.Value);
                    break;
                case "ExcessLiquidity":
                    ExcessLiquidity = ParseDecimal(e.Value);
                    break;
                case "UnrealizedPnL":
                    UnrealizedPnL = ParseDecimal(e.Value);
                    break;
                case "RealizedPnL":
                    RealizedPnL = ParseDecimal(e.Value);
                    break;
                case "GrossPositionValue":
                    GrossPositionValue = ParseDecimal(e.Value);
                    break;
                case "StockMarketValue":
                    StockMarketValue = ParseDecimal(e.Value);
                    break;
                case "OptionMarketValue":
                    OptionMarketValue = ParseDecimal(e.Value);
                    break;
                case "FuturesPNL":
                    FuturesPnL = ParseDecimal(e.Value);
                    break;
            }

            // Add to detailed list
            var existing = AllSummaryItems.FirstOrDefault(i => i.Tag == e.Tag);
            if (existing != null)
            {
                existing.Value = e.Value;
                existing.Currency = e.Currency;
            }
            else
            {
                AllSummaryItems.Add(new AccountSummaryItem
                {
                    Tag = e.Tag,
                    Value = e.Value,
                    Currency = e.Currency
                });
            }
        });
    }

    private static decimal ParseDecimal(string value)
    {
        return decimal.TryParse(value, out var result) ? result : 0;
    }
}
