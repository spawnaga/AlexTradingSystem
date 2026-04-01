using IBApi;
using Serilog;
using AlexTradingSystem.IB;
using AlexTradingSystem.Models;

namespace AlexTradingSystem.Services;

/// <summary>
/// Interactive Brokers Service - Manages connection to TWS or IB Gateway
///
/// USES THE OFFICIAL IB TWS API (IB.TWS.CSharpApi NuGet package)
///
/// IMPORTANT: This requires TWS or IB Gateway to be running!
///
/// Connection Ports:
/// - TWS Paper Trading: 7497
/// - TWS Live Trading: 7496
/// - IB Gateway Paper: 4002
/// - IB Gateway Live: 4001
///
/// Before connecting:
/// 1. Open TWS or IB Gateway
/// 2. Go to Configuration → API → Settings
/// 3. Enable "Enable ActiveX and Socket Clients"
/// 4. Add 127.0.0.1 to "Trusted IPs"
/// 5. Note the socket port number
/// </summary>
public class IBService : IDisposable
{
    private readonly IBWrapper _wrapper;
    private readonly EClientSocket _clientSocket;
    private readonly EReaderSignal _signal;
    private EReader? _reader;
    private Thread? _processingThread;

    private int _nextRequestId;
    private readonly Dictionary<int, string> _marketDataRequests = new();
    private readonly Dictionary<int, string> _historicalDataRequests = new();
    private bool _isDisposed;

    // Connection settings
    public string Host { get; set; } = "127.0.0.1";
    public int TwsPaperPort { get; set; } = 7497;
    public int TwsLivePort { get; set; } = 7496;
    public int GatewayPaperPort { get; set; } = 4002;
    public int GatewayLivePort { get; set; } = 4001;
    public int ClientId { get; set; } = 1;

    public bool IsConnected => _clientSocket.IsConnected();
    public int NextOrderId { get; private set; }

    // Events for UI updates
    public event EventHandler<bool>? ConnectionStatusChanged;
    public event EventHandler<string>? ConnectionError;
    public event EventHandler<AccountSummaryEventArgs>? AccountSummaryReceived;
    public event EventHandler<TickPriceEventArgs>? TickPriceReceived;
    public event EventHandler<PositionEventArgs>? PositionReceived;
    public event EventHandler<OrderStatusEventArgs>? OrderStatusReceived;
    public event EventHandler<HistoricalDataEventArgs>? HistoricalDataReceived;
    public event EventHandler<string>? HistoricalDataComplete;

    public IBService()
    {
        _wrapper = new IBWrapper();
        _signal = new EReaderMonitorSignal();
        _clientSocket = new EClientSocket(_wrapper, _signal);

        // Wire up wrapper events
        _wrapper.NextValidIdReceived += OnNextValidId;
        _wrapper.ConnectionClosed += OnConnectionClosed;
        _wrapper.ErrorReceived += OnError;
        _wrapper.AccountSummaryReceived += OnAccountSummary;
        _wrapper.TickPriceReceived += OnTickPrice;
        _wrapper.PositionReceived += OnPosition;
        _wrapper.OrderStatusReceived += OnOrderStatus;
        _wrapper.HistoricalDataReceived += OnHistoricalData;
        _wrapper.HistoricalDataEndReceived += OnHistoricalDataEnd;
    }

    private void OnError(int id, int errorCode, string errorMsg)
    {
        // Some error codes are just informational
        if (errorCode == 2104 || errorCode == 2106 || errorCode == 2158) return;

        ConnectionError?.Invoke(this, $"[{errorCode}] {errorMsg}");
    }

    private void OnTickPrice(int reqId, int tickType, double price, TickAttrib attribs)
    {
        if (!_marketDataRequests.TryGetValue(reqId, out var symbol)) return;

        var eventTickType = tickType switch
        {
            1 => Models.TickType.Bid,    // BID
            2 => Models.TickType.Ask,    // ASK
            4 => Models.TickType.Last,   // LAST
            _ => Models.TickType.Unknown
        };

        if (eventTickType != Models.TickType.Unknown)
        {
            TickPriceReceived?.Invoke(this, new TickPriceEventArgs
            {
                Symbol = symbol,
                TickType = eventTickType,
                Price = (decimal)price
            });
        }
    }

    private void OnPosition(string account, Contract contract, double pos, double avgCost)
    {
        PositionReceived?.Invoke(this, new PositionEventArgs
        {
            Symbol = contract.Symbol,
            SecType = contract.SecType,
            Quantity = (decimal)pos,
            AvgCost = (decimal)avgCost
        });
    }

    private void OnOrderStatus(int orderId, string status, double filled, double remaining,
        double avgFillPrice, int permId, int parentId, double lastFillPrice, int clientId,
        string whyHeld, double mktCapPrice)
    {
        OrderStatusReceived?.Invoke(this, new OrderStatusEventArgs
        {
            OrderId = orderId,
            Status = status,
            Filled = (decimal)filled,
            Remaining = (decimal)remaining,
            AvgFillPrice = (decimal)avgFillPrice
        });
    }

    private void OnNextValidId(int orderId)
    {
        NextOrderId = orderId;
        Log.Information("Received next valid order ID: {Id}", orderId);
    }

    private void OnConnectionClosed()
    {
        Log.Warning("IB connection closed");
        ConnectionStatusChanged?.Invoke(this, false);
    }

    private void OnAccountSummary(int reqId, string account, string tag, string value, string currency)
    {
        AccountSummaryReceived?.Invoke(this, new AccountSummaryEventArgs
        {
            AccountId = account,
            Tag = tag,
            Value = value,
            Currency = currency
        });
    }

    private void OnHistoricalData(int reqId, Bar bar)
    {
        if (!_historicalDataRequests.TryGetValue(reqId, out var symbol)) return;

        // Parse the date - IB format varies
        DateTime date;
        if (bar.Time.Length == 8) // YYYYMMDD
        {
            date = DateTime.ParseExact(bar.Time, "yyyyMMdd", null);
        }
        else
        {
            date = DateTime.TryParse(bar.Time, out var parsed) ? parsed : DateTime.Now;
        }

        HistoricalDataReceived?.Invoke(this, new HistoricalDataEventArgs
        {
            Symbol = symbol,
            Date = date,
            Open = (decimal)bar.Open,
            High = (decimal)bar.High,
            Low = (decimal)bar.Low,
            Close = (decimal)bar.Close,
            Volume = bar.Volume
        });
    }

    private void OnHistoricalDataEnd(int reqId, string startDate, string endDate)
    {
        if (_historicalDataRequests.TryGetValue(reqId, out var symbol))
        {
            HistoricalDataComplete?.Invoke(this, symbol);
            _historicalDataRequests.Remove(reqId);
        }
    }

    /// <summary>
    /// Connect to IB TWS or Gateway. Tries TWS first, then Gateway.
    /// </summary>
    public async Task<bool> ConnectAsync(bool useLive = false)
    {
        if (IsConnected)
        {
            Log.Information("Already connected to IB");
            return true;
        }

        // Try TWS first
        var twsPort = useLive ? TwsLivePort : TwsPaperPort;
        Log.Information("Attempting to connect to TWS on port {Port}...", twsPort);

        if (TryConnect(twsPort))
        {
            return true;
        }

        // Try Gateway
        var gatewayPort = useLive ? GatewayLivePort : GatewayPaperPort;
        Log.Information("TWS connection failed. Trying IB Gateway on port {Port}...", gatewayPort);

        if (TryConnect(gatewayPort))
        {
            return true;
        }

        var errorMsg = $"Failed to connect to IB. Make sure TWS or IB Gateway is running.\n\n" +
                       $"Tried ports:\n" +
                       $"- TWS: {twsPort}\n" +
                       $"- Gateway: {gatewayPort}\n\n" +
                       $"Check that:\n" +
                       $"1. TWS or IB Gateway is running\n" +
                       $"2. API connections are enabled in settings\n" +
                       $"3. Socket port is correct\n" +
                       $"4. 127.0.0.1 is in trusted IPs";

        Log.Error(errorMsg);
        ConnectionError?.Invoke(this, errorMsg);
        return false;
    }

    private bool TryConnect(int port)
    {
        try
        {
            _clientSocket.eConnect(Host, port, ClientId);

            if (_clientSocket.IsConnected())
            {
                // Start the reader thread
                _reader = new EReader(_clientSocket, _signal);
                _reader.Start();

                // Start processing thread
                _processingThread = new Thread(ProcessMessages)
                {
                    IsBackground = true,
                    Name = "IB Message Processor"
                };
                _processingThread.Start();

                Log.Information("Connected to IB on port {Port}", port);
                ConnectionStatusChanged?.Invoke(this, true);
                return true;
            }
        }
        catch (Exception ex)
        {
            Log.Warning("Failed to connect to port {Port}: {Message}", port, ex.Message);
        }

        return false;
    }

    private void ProcessMessages()
    {
        while (_clientSocket.IsConnected())
        {
            _signal.waitForSignal();
            _reader?.processMsgs();
        }
    }

    /// <summary>
    /// Connect to a specific port
    /// </summary>
    public async Task<bool> ConnectToPortAsync(int port)
    {
        if (IsConnected)
        {
            Disconnect();
        }

        Log.Information("Connecting to IB on port {Port}...", port);

        if (TryConnect(port))
        {
            return true;
        }

        var errorMsg = $"Failed to connect to IB on port {port}. Make sure TWS or IB Gateway is running.";
        Log.Error(errorMsg);
        ConnectionError?.Invoke(this, errorMsg);
        return false;
    }

    /// <summary>
    /// Disconnect from IB
    /// </summary>
    public void Disconnect()
    {
        _clientSocket.eDisconnect();
        _marketDataRequests.Clear();
        _historicalDataRequests.Clear();
        ConnectionStatusChanged?.Invoke(this, false);
    }

    /// <summary>
    /// Request account summary data
    /// </summary>
    public void RequestAccountSummary()
    {
        if (!IsConnected)
        {
            Log.Warning("Cannot request account summary - not connected to IB");
            return;
        }

        var reqId = ++_nextRequestId;
        _clientSocket.reqAccountSummary(reqId, "All",
            "AccountType,NetLiquidation,TotalCashValue,SettledCash,BuyingPower," +
            "EquityWithLoanValue,InitMarginReq,MaintMarginReq,ExcessLiquidity," +
            "UnrealizedPnL,RealizedPnL,GrossPositionValue");

        Log.Debug("Requested account summary (reqId: {ReqId})", reqId);
    }

    /// <summary>
    /// Request real-time market data for a symbol
    /// </summary>
    public void RequestMarketData(string symbol, string secType = "STK", string exchange = "SMART", string currency = "USD")
    {
        if (!IsConnected)
        {
            Log.Warning("Cannot request market data - not connected to IB");
            return;
        }

        var reqId = ++_nextRequestId;
        _marketDataRequests[reqId] = symbol;

        var contract = new Contract
        {
            Symbol = symbol.ToUpper(),
            SecType = secType,
            Exchange = exchange,
            Currency = currency
        };

        _clientSocket.reqMktData(reqId, contract, "", false, false, null);
        Log.Debug("Requested market data for {Symbol} (reqId: {ReqId})", symbol, reqId);
    }

    /// <summary>
    /// Cancel market data subscription
    /// </summary>
    public void CancelMarketData(string symbol)
    {
        var reqId = _marketDataRequests.FirstOrDefault(x => x.Value == symbol).Key;
        if (reqId > 0)
        {
            _clientSocket.cancelMktData(reqId);
            _marketDataRequests.Remove(reqId);
        }
    }

    /// <summary>
    /// Request historical price data
    /// </summary>
    public void RequestHistoricalData(string symbol, string duration, string barSize,
        string secType = "STK", string exchange = "SMART", string currency = "USD")
    {
        if (!IsConnected)
        {
            Log.Warning("Cannot request historical data - not connected to IB");
            return;
        }

        var reqId = ++_nextRequestId;
        _historicalDataRequests[reqId] = symbol;

        var contract = new Contract
        {
            Symbol = symbol.ToUpper(),
            SecType = secType,
            Exchange = exchange,
            Currency = currency
        };

        // Empty endDateTime means "now"
        _clientSocket.reqHistoricalData(reqId, contract, "", duration, barSize, "TRADES", 1, 1, false, null);
        Log.Debug("Requested historical data for {Symbol} ({Duration}, {BarSize}) (reqId: {ReqId})",
            symbol, duration, barSize, reqId);
    }

    /// <summary>
    /// Request all positions
    /// </summary>
    public void RequestPositions()
    {
        if (!IsConnected)
        {
            Log.Warning("Cannot request positions - not connected to IB");
            return;
        }

        _clientSocket.reqPositions();
        Log.Debug("Requested positions");
    }

    /// <summary>
    /// Request open orders
    /// </summary>
    public void RequestOpenOrders()
    {
        if (!IsConnected)
        {
            Log.Warning("Cannot request open orders - not connected to IB");
            return;
        }

        _clientSocket.reqAllOpenOrders();
        Log.Debug("Requested open orders");
    }

    /// <summary>
    /// Place an order
    /// </summary>
    public void PlaceOrder(OrderRequest request)
    {
        if (!IsConnected)
        {
            Log.Warning("Cannot place order - not connected to IB");
            return;
        }

        var contract = new Contract
        {
            Symbol = request.Symbol.ToUpper(),
            SecType = request.SecType,
            Exchange = "SMART",
            Currency = "USD"
        };

        var order = new Order
        {
            Action = request.Action,
            OrderType = request.OrderType,
            TotalQuantity = request.Quantity,
            LmtPrice = (double)request.LimitPrice,
            AuxPrice = (double)request.StopPrice
        };

        var orderId = NextOrderId++;
        _clientSocket.placeOrder(orderId, contract, order);

        Log.Information("Placed order #{OrderId}: {Action} {Qty} {Symbol} @ {Type}",
            orderId, request.Action, request.Quantity, request.Symbol, request.OrderType);
    }

    /// <summary>
    /// Cancel an order
    /// </summary>
    public void CancelOrder(int orderId)
    {
        if (!IsConnected)
        {
            Log.Warning("Cannot cancel order - not connected to IB");
            return;
        }

        _clientSocket.cancelOrder(orderId);
        Log.Information("Cancelled order #{OrderId}", orderId);
    }

    /// <summary>
    /// Cancel all open orders
    /// </summary>
    public void CancelAllOrders()
    {
        if (!IsConnected)
        {
            Log.Warning("Cannot cancel orders - not connected to IB");
            return;
        }

        _clientSocket.reqGlobalCancel();
        Log.Information("Requested global cancel of all orders");
    }

    public void Dispose()
    {
        if (_isDisposed) return;
        _isDisposed = true;

        if (IsConnected)
        {
            Disconnect();
        }
    }
}
