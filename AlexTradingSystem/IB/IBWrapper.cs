using IBApi;
using Serilog;

namespace AlexTradingSystem.IB;

/// <summary>
/// Implementation of EWrapper - receives all callbacks from TWS/Gateway.
///
/// LEARNING NOTE: The IB API uses a callback pattern.
/// When you request data, IB calls methods on this wrapper to deliver results.
/// We expose C# events so other parts of our app can subscribe.
///
/// This implementation is compatible with InteractiveBrokers.TwsClient NuGet package.
/// </summary>
public class IBWrapper : EWrapper
{
    // Events for connection
    public event Action<int>? NextValidIdReceived;
    public event Action? ConnectionClosed;
    public event Action<int, int, string>? ErrorReceived;

    // Events for account data
    public event Action<int, string, string, string, string>? AccountSummaryReceived;
    public event Action<int>? AccountSummaryEndReceived;

    // Events for market data
    public event Action<int, int, double, TickAttrib>? TickPriceReceived;
    public event Action<int, int, int>? TickSizeReceived;
    public event Action<int, int, string>? TickStringReceived;

    // Events for positions
    public event Action<string, Contract, double, double>? PositionReceived;
    public event Action? PositionEndReceived;

    // Events for orders
    public event Action<int, string, double, double, double, int, int, double, int, string, double>? OrderStatusReceived;
    public event Action<int, Contract, Order, OrderState>? OpenOrderReceived;
    public event Action? OpenOrderEndReceived;

    // Events for historical data
    public event Action<int, Bar>? HistoricalDataReceived;
    public event Action<int, string, string>? HistoricalDataEndReceived;

    #region Connection & Error

    public void nextValidId(int orderId)
    {
        Log.Information("IB: Next valid order ID: {OrderId}", orderId);
        NextValidIdReceived?.Invoke(orderId);
    }

    public void connectionClosed()
    {
        Log.Warning("IB: Connection closed");
        ConnectionClosed?.Invoke();
    }

    public void error(Exception e)
    {
        Log.Error(e, "IB Error (Exception)");
        ErrorReceived?.Invoke(-1, -1, e.Message);
    }

    public void error(string str)
    {
        Log.Error("IB Error: {Message}", str);
        ErrorReceived?.Invoke(-1, -1, str);
    }

    public void error(int id, int errorCode, string errorMsg)
    {
        // Common non-error codes
        if (errorCode == 2104 || errorCode == 2106 || errorCode == 2158)
        {
            // Market data farm connection messages - informational
            Log.Information("IB Info [{Code}]: {Message}", errorCode, errorMsg);
            return;
        }

        if (errorCode == 2103 || errorCode == 2105)
        {
            // Market data farm disconnected - warning
            Log.Warning("IB Warning [{Code}]: {Message}", errorCode, errorMsg);
            return;
        }

        Log.Error("IB Error [{Code}] ReqId={Id}: {Message}", errorCode, id, errorMsg);
        ErrorReceived?.Invoke(id, errorCode, errorMsg);
    }

    #endregion

    #region Account Data

    public void accountSummary(int reqId, string account, string tag, string value, string currency)
    {
        Log.Debug("IB AccountSummary: {Account} {Tag}={Value} {Currency}", account, tag, value, currency);
        AccountSummaryReceived?.Invoke(reqId, account, tag, value, currency);
    }

    public void accountSummaryEnd(int reqId)
    {
        AccountSummaryEndReceived?.Invoke(reqId);
    }

    public void updateAccountValue(string key, string value, string currency, string accountName) { }

    public void updatePortfolio(Contract contract, double position, double marketPrice, double marketValue,
        double averageCost, double unrealizedPNL, double realizedPNL, string accountName) { }

    public void updateAccountTime(string timestamp) { }
    public void accountDownloadEnd(string account) { }

    #endregion

    #region Market Data

    public void tickPrice(int tickerId, int field, double price, TickAttrib attribs)
    {
        Log.Debug("IB TickPrice: ReqId={ReqId} Field={Field} Price={Price}", tickerId, field, price);
        TickPriceReceived?.Invoke(tickerId, field, price, attribs);
    }

    public void tickSize(int tickerId, int field, int size)
    {
        TickSizeReceived?.Invoke(tickerId, field, size);
    }

    public void tickString(int tickerId, int tickType, string value)
    {
        TickStringReceived?.Invoke(tickerId, tickType, value);
    }

    public void tickGeneric(int tickerId, int field, double value) { }

    public void tickEFP(int tickerId, int tickType, double basisPoints, string formattedBasisPoints,
        double impliedFuture, int holdDays, string futureLastTradeDate, double dividendImpact, double dividendsToLastTradeDate) { }

    public void tickSnapshotEnd(int tickerId) { }
    public void marketDataType(int reqId, int marketDataType) { }
    public void tickReqParams(int tickerId, double minTick, string bboExchange, int snapshotPermissions) { }

    public void tickOptionComputation(int tickerId, int field, double impliedVolatility, double delta,
        double optPrice, double pvDividend, double gamma, double vega, double theta, double undPrice) { }

    #endregion

    #region Positions

    public void position(string account, Contract contract, double pos, double avgCost)
    {
        Log.Debug("IB Position: {Symbol} Qty={Qty} AvgCost={AvgCost}", contract.Symbol, pos, avgCost);
        PositionReceived?.Invoke(account, contract, pos, avgCost);
    }

    public void positionEnd()
    {
        PositionEndReceived?.Invoke();
    }

    public void positionMulti(int requestId, string account, string modelCode, Contract contract, double pos, double avgCost) { }
    public void positionMultiEnd(int requestId) { }

    #endregion

    #region Orders

    public void orderStatus(int orderId, string status, double filled, double remaining, double avgFillPrice,
        int permId, int parentId, double lastFillPrice, int clientId, string whyHeld, double mktCapPrice)
    {
        Log.Information("IB OrderStatus: #{OrderId} {Status} Filled={Filled} Remaining={Remaining}",
            orderId, status, filled, remaining);
        OrderStatusReceived?.Invoke(orderId, status, filled, remaining, avgFillPrice,
            permId, parentId, lastFillPrice, clientId, whyHeld, mktCapPrice);
    }

    public void openOrder(int orderId, Contract contract, Order order, OrderState orderState)
    {
        Log.Debug("IB OpenOrder: #{OrderId} {Symbol} {Action} {Qty}",
            orderId, contract.Symbol, order.Action, order.TotalQuantity);
        OpenOrderReceived?.Invoke(orderId, contract, order, orderState);
    }

    public void openOrderEnd()
    {
        OpenOrderEndReceived?.Invoke();
    }

    public void execDetails(int reqId, Contract contract, Execution execution) { }
    public void execDetailsEnd(int reqId) { }
    public void commissionReport(CommissionReport commissionReport) { }

    #endregion

    #region Historical Data

    public void historicalData(int reqId, Bar bar)
    {
        Log.Debug("IB HistoricalData: ReqId={ReqId} Time={Time} O={Open} H={High} L={Low} C={Close}",
            reqId, bar.Time, bar.Open, bar.High, bar.Low, bar.Close);
        HistoricalDataReceived?.Invoke(reqId, bar);
    }

    public void historicalDataEnd(int reqId, string startDate, string endDate)
    {
        Log.Debug("IB HistoricalDataEnd: ReqId={ReqId}", reqId);
        HistoricalDataEndReceived?.Invoke(reqId, startDate, endDate);
    }

    public void historicalDataUpdate(int reqId, Bar bar) { }

    #endregion

    #region Contract Details

    public void contractDetails(int reqId, ContractDetails contractDetails) { }
    public void contractDetailsEnd(int reqId) { }
    public void bondContractDetails(int reqId, ContractDetails contract) { }

    #endregion

    #region Market Depth

    public void updateMktDepth(int tickerId, int position, int operation, int side, double price, int size) { }

    public void updateMktDepthL2(int tickerId, int position, string marketMaker, int operation, int side, double price, int size, bool isSmartDepth) { }

    #endregion

    #region News

    public void updateNewsBulletin(int msgId, int msgType, string message, string origExchange) { }

    #endregion

    #region Other Required EWrapper Methods

    public void currentTime(long time) { }

    public void managedAccounts(string accountsList)
    {
        Log.Information("IB ManagedAccounts: {Accounts}", accountsList);
    }

    public void receiveFA(int faDataType, string faXmlData) { }
    public void fundamentalData(int reqId, string data) { }
    public void deltaNeutralValidation(int reqId, DeltaNeutralContract deltaNeutralContract) { }
    public void orderBound(long orderId, int apiClientId, int apiOrderId) { }
    public void completedOrder(Contract contract, Order order, OrderState orderState) { }
    public void completedOrdersEnd() { }
    public void displayGroupList(int reqId, string groups) { }
    public void displayGroupUpdated(int reqId, string contractInfo) { }
    public void verifyMessageAPI(string apiData) { }
    public void verifyCompleted(bool isSuccessful, string errorText) { }
    public void verifyAndAuthMessageAPI(string apiData, string xyzChallenge) { }
    public void verifyAndAuthCompleted(bool isSuccessful, string errorText) { }

    public void connectAck()
    {
        Log.Information("IB: Connection acknowledged");
    }

    public void scannerParameters(string xml) { }
    public void scannerData(int reqId, int rank, ContractDetails contractDetails, string distance, string benchmark, string projection, string legsStr) { }
    public void scannerDataEnd(int reqId) { }

    public void realtimeBar(int reqId, long date, double open, double high, double low, double close, long volume, double WAP, int count) { }

    public void securityDefinitionOptionParameter(int reqId, string exchange, int underlyingConId, string tradingClass, string multiplier, HashSet<string> expirations, HashSet<double> strikes) { }
    public void securityDefinitionOptionParameterEnd(int reqId) { }

    public void softDollarTiers(int reqId, SoftDollarTier[] tiers) { }
    public void familyCodes(FamilyCode[] familyCodes) { }
    public void symbolSamples(int reqId, ContractDescription[] contractDescriptions) { }
    public void mktDepthExchanges(DepthMktDataDescription[] depthMktDataDescriptions) { }
    public void tickNews(int tickerId, long timeStamp, string providerCode, string articleId, string headline, string extraData) { }
    public void smartComponents(int reqId, Dictionary<int, KeyValuePair<string, char>> theMap) { }

    public void tickByTickAllLast(int reqId, int tickType, long time, double price, int size, TickAttribLast tickAttribLast, string exchange, string specialConditions) { }
    public void tickByTickBidAsk(int reqId, long time, double bidPrice, double askPrice, int bidSize, int askSize, TickAttribBidAsk tickAttribBidAsk) { }
    public void tickByTickMidPoint(int reqId, long time, double midPoint) { }

    public void newsProviders(NewsProvider[] newsProviders) { }
    public void newsArticle(int requestId, int articleType, string articleText) { }
    public void historicalNews(int requestId, string time, string providerCode, string articleId, string headline) { }
    public void historicalNewsEnd(int requestId, bool hasMore) { }
    public void headTimestamp(int reqId, string headTimestamp) { }
    public void histogramData(int reqId, HistogramEntry[] data) { }
    public void rerouteMktDataReq(int reqId, int conId, string exchange) { }
    public void rerouteMktDepthReq(int reqId, int conId, string exchange) { }
    public void marketRule(int marketRuleId, PriceIncrement[] priceIncrements) { }

    public void pnl(int reqId, double dailyPnL, double unrealizedPnL, double realizedPnL) { }
    public void pnlSingle(int reqId, int pos, double dailyPnL, double unrealizedPnL, double realizedPnL, double value) { }

    public void historicalTicks(int reqId, HistoricalTick[] ticks, bool done) { }
    public void historicalTicksBidAsk(int reqId, HistoricalTickBidAsk[] ticks, bool done) { }
    public void historicalTicksLast(int reqId, HistoricalTickLast[] ticks, bool done) { }

    public void accountUpdateMulti(int requestId, string account, string modelCode, string key, string value, string currency) { }
    public void accountUpdateMultiEnd(int requestId) { }

    #endregion
}
