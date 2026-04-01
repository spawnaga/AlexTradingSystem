# Alex Trading System - Complete Learning Guide

This guide will help you master C#, WPF, MVVM, and Rider IDE using this trading system as your learning project.

---

## Table of Contents

1. [Getting Started with Rider IDE](#1-getting-started-with-rider-ide)
2. [C# Fundamentals](#2-c-fundamentals)
3. [WPF (Windows Presentation Foundation)](#3-wpf-windows-presentation-foundation)
4. [MVVM Pattern](#4-mvvm-pattern)
5. [Data Binding Deep Dive](#5-data-binding-deep-dive)
6. [Async Programming](#6-async-programming)
7. [Dependency Injection](#7-dependency-injection)
8. [Interactive Brokers API](#8-interactive-brokers-api)
9. [Practice Exercises](#9-practice-exercises)
10. [Debugging Tips](#10-debugging-tips)
11. [Next Steps](#11-next-steps)

---

## 1. Getting Started with Rider IDE

### 1.1 Solution Explorer (Left Panel)

The **Solution Explorer** shows your project structure:
```
Solution 'AlexTradingSystem'
└── AlexTradingSystem (Project)
    ├── Dependencies (NuGet packages)
    ├── ViewModels/
    ├── Views/
    ├── Models/
    ├── Services/
    └── Converters/
```

**Try This:**
- Double-click any `.cs` file to open it
- Double-click any `.xaml` file to see the XAML designer
- Right-click folders to add new items

### 1.2 Essential Keyboard Shortcuts

| Shortcut | Action |
|----------|--------|
| `F5` | Run with debugging |
| `Ctrl+F5` | Run without debugging |
| `F9` | Toggle breakpoint |
| `F10` | Step over (debugging) |
| `F11` | Step into (debugging) |
| `Ctrl+.` | Quick actions/fixes |
| `Ctrl+Space` | IntelliSense (code completion) |
| `Ctrl+Click` | Go to definition |
| `Ctrl+Shift+F` | Find in files |
| `Alt+Enter` | Show context actions |
| `Ctrl+B` | Build solution |
| `Ctrl+/` | Comment/uncomment line |

### 1.3 Useful Windows

- **View → Tool Windows → NuGet** - Manage packages
- **View → Tool Windows → Terminal** - Command line
- **View → Tool Windows → Git** - Version control
- **View → Tool Windows → TODO** - See all TODO comments

### 1.4 XAML Preview

When viewing `.xaml` files:
- Click "Preview" tab at bottom to see live preview
- Changes update in real-time
- Use split view for code + preview

---

## 2. C# Fundamentals

### 2.1 Variables and Types

```csharp
// Basic types
int quantity = 100;              // Whole numbers
decimal price = 450.50m;         // Money (use 'm' suffix)
double percentage = 5.5;         // Floating point
string symbol = "AAPL";          // Text
bool isConnected = true;         // True/false
DateTime now = DateTime.Now;     // Date and time

// Type inference with 'var'
var message = "Hello";           // Compiler knows it's string
var items = new List<string>();  // Compiler knows the type
```

**📁 See in project:** `Models/TradingModels.cs` - Look at property declarations

### 2.2 Properties

Properties are the C# way to expose data with control:

```csharp
// Auto-property (most common)
public string Symbol { get; set; }

// Property with backing field
private decimal _price;
public decimal Price
{
    get => _price;
    set
    {
        if (value < 0)
            throw new ArgumentException("Price cannot be negative");
        _price = value;
    }
}

// Read-only property (calculated)
public decimal TotalValue => Quantity * Price;
```

**📁 See in project:** `Models/TradingModels.cs` - `PositionInfo` class

### 2.3 Classes and Objects

```csharp
// Define a class
public class Order
{
    // Properties (data)
    public string Symbol { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }

    // Constructor (runs when creating new object)
    public Order(string symbol, int quantity)
    {
        Symbol = symbol;
        Quantity = quantity;
    }

    // Method (action)
    public decimal CalculateTotal()
    {
        return Quantity * Price;
    }
}

// Create an object (instance)
var order = new Order("AAPL", 100);
order.Price = 175.50m;
var total = order.CalculateTotal();
```

**📁 See in project:** `Models/TradingModels.cs` - `OrderRequest` class

### 2.4 Collections

```csharp
// List - ordered, can add/remove
List<string> symbols = new List<string>();
symbols.Add("AAPL");
symbols.Add("MSFT");
var first = symbols[0];  // "AAPL"

// Dictionary - key-value pairs
Dictionary<string, decimal> prices = new();
prices["AAPL"] = 175.50m;
prices["MSFT"] = 420.00m;
var applePrice = prices["AAPL"];

// ObservableCollection - List that notifies UI of changes
ObservableCollection<Order> orders = new();
orders.Add(new Order("AAPL", 100));  // UI automatically updates!
```

**📁 See in project:** `ViewModels/DashboardViewModel.cs` - `Watchlist` property

### 2.5 LINQ (Language Integrated Query)

LINQ lets you query collections like a database:

```csharp
var positions = new List<Position>();

// Filter with Where
var profitable = positions.Where(p => p.UnrealizedPnL > 0);

// Transform with Select
var symbols = positions.Select(p => p.Symbol);

// Find single item
var apple = positions.FirstOrDefault(p => p.Symbol == "AAPL");

// Aggregate
var totalValue = positions.Sum(p => p.MarketValue);
var avgCost = positions.Average(p => p.AvgCost);

// Chain multiple operations
var topProfitable = positions
    .Where(p => p.UnrealizedPnL > 0)
    .OrderByDescending(p => p.UnrealizedPnL)
    .Take(5);
```

**📁 See in project:** `ViewModels/PositionsViewModel.cs` - `UpdateTotals()` method

### 2.6 Null Safety

```csharp
// Nullable types (can be null)
string? name = null;           // '?' means nullable
int? quantity = null;

// Null checks
if (name != null)
{
    Console.WriteLine(name.Length);
}

// Null conditional operator (?.)
var length = name?.Length;     // Returns null if name is null

// Null coalescing (??)
var displayName = name ?? "Unknown";  // Use "Unknown" if name is null

// Null coalescing assignment (??=)
name ??= "Default";            // Assign only if null
```

**📁 See in project:** `Services/IBService.cs` - Event handling with `?.Invoke()`

---

## 3. WPF (Windows Presentation Foundation)

### 3.1 XAML Basics

XAML is XML-based markup for defining UI:

```xml
<!-- Elements are controls -->
<Button Content="Click Me"/>

<!-- Attributes set properties -->
<Button Content="Click Me"
        Width="100"
        Height="30"
        Background="Blue"/>

<!-- Nested elements -->
<StackPanel>
    <TextBlock Text="Name:"/>
    <TextBox Width="200"/>
</StackPanel>
```

**📁 See in project:** `MainWindow.xaml` - Main layout structure

### 3.2 Common Controls

```xml
<!-- Text display -->
<TextBlock Text="Hello World" FontSize="24" FontWeight="Bold"/>

<!-- Text input -->
<TextBox Text="{Binding UserInput}" Width="200"/>

<!-- Button -->
<Button Content="Submit" Command="{Binding SubmitCommand}"/>

<!-- ComboBox (dropdown) -->
<ComboBox ItemsSource="{Binding Options}"
          SelectedItem="{Binding SelectedOption}"/>

<!-- CheckBox -->
<CheckBox Content="Enable feature" IsChecked="{Binding IsEnabled}"/>

<!-- DataGrid (table) -->
<DataGrid ItemsSource="{Binding Items}" AutoGenerateColumns="False">
    <DataGrid.Columns>
        <DataGridTextColumn Header="Name" Binding="{Binding Name}"/>
        <DataGridTextColumn Header="Value" Binding="{Binding Value}"/>
    </DataGrid.Columns>
</DataGrid>
```

**📁 See in project:** `Views/OrderEntryView.xaml` - Form controls

### 3.3 Layout Containers

```xml
<!-- StackPanel - stacks children vertically or horizontally -->
<StackPanel Orientation="Vertical">
    <Button Content="First"/>
    <Button Content="Second"/>
    <Button Content="Third"/>
</StackPanel>

<!-- Grid - rows and columns -->
<Grid>
    <Grid.RowDefinitions>
        <RowDefinition Height="Auto"/>    <!-- Size to content -->
        <RowDefinition Height="*"/>       <!-- Fill remaining -->
        <RowDefinition Height="100"/>     <!-- Fixed size -->
    </Grid.RowDefinitions>
    <Grid.ColumnDefinitions>
        <ColumnDefinition Width="200"/>
        <ColumnDefinition Width="*"/>
    </Grid.ColumnDefinitions>

    <TextBlock Grid.Row="0" Grid.Column="0" Text="Top Left"/>
    <TextBlock Grid.Row="0" Grid.Column="1" Text="Top Right"/>
    <TextBlock Grid.Row="1" Grid.Column="0" Grid.ColumnSpan="2" Text="Spans both"/>
</Grid>

<!-- UniformGrid - equal-sized cells -->
<UniformGrid Columns="3">
    <Button Content="1"/>
    <Button Content="2"/>
    <Button Content="3"/>
</UniformGrid>

<!-- DockPanel - dock to edges -->
<DockPanel>
    <Menu DockPanel.Dock="Top"/>
    <StatusBar DockPanel.Dock="Bottom"/>
    <TreeView DockPanel.Dock="Left" Width="200"/>
    <ContentControl/>  <!-- Fills remaining space -->
</DockPanel>
```

**📁 See in project:** `MainWindow.xaml` - Grid with sidebar layout

### 3.4 Styles and Resources

```xml
<!-- Define style in Resources -->
<Window.Resources>
    <Style x:Key="HeaderStyle" TargetType="TextBlock">
        <Setter Property="FontSize" Value="24"/>
        <Setter Property="FontWeight" Value="Bold"/>
        <Setter Property="Foreground" Value="DarkBlue"/>
    </Style>
</Window.Resources>

<!-- Use the style -->
<TextBlock Text="My Header" Style="{StaticResource HeaderStyle}"/>

<!-- Style with triggers (conditional) -->
<Style TargetType="Button">
    <Style.Triggers>
        <Trigger Property="IsMouseOver" Value="True">
            <Setter Property="Background" Value="LightBlue"/>
        </Trigger>
    </Style.Triggers>
</Style>
```

**📁 See in project:** `App.xaml` - Material Design theme resources

### 3.5 Data Templates

Data templates define how data objects are displayed:

```xml
<!-- Define how a WatchlistItem should look -->
<DataTemplate DataType="{x:Type models:WatchlistItem}">
    <StackPanel Orientation="Horizontal">
        <TextBlock Text="{Binding Symbol}" FontWeight="Bold" Width="60"/>
        <TextBlock Text="{Binding LastPrice, StringFormat=C2}" Width="80"/>
        <TextBlock Text="{Binding Change, StringFormat=+0.00;-0.00}"
                   Foreground="{Binding Change, Converter={StaticResource PnLConverter}}"/>
    </StackPanel>
</DataTemplate>
```

**📁 See in project:** `MainWindow.xaml` - ViewModel to View mapping

---

## 4. MVVM Pattern

### 4.1 What is MVVM?

MVVM separates your code into three parts:

```
┌─────────────────────────────────────────────────────────────┐
│                         VIEW                                 │
│   (XAML - What user sees)                                   │
│   • Buttons, TextBoxes, Lists                               │
│   • No business logic!                                      │
└─────────────────────┬───────────────────────────────────────┘
                      │ Data Binding
                      ▼
┌─────────────────────────────────────────────────────────────┐
│                     VIEWMODEL                                │
│   (C# - Presentation Logic)                                 │
│   • Properties for data                                     │
│   • Commands for actions                                    │
│   • Notifies View of changes                                │
└─────────────────────┬───────────────────────────────────────┘
                      │ References
                      ▼
┌─────────────────────────────────────────────────────────────┐
│                       MODEL                                  │
│   (C# - Data & Business Logic)                              │
│   • Data classes                                            │
│   • Services (API calls)                                    │
│   • Business rules                                          │
└─────────────────────────────────────────────────────────────┘
```

### 4.2 Why MVVM?

1. **Testability** - ViewModels can be unit tested without UI
2. **Separation** - Designers can work on XAML, developers on C#
3. **Maintainability** - Changes in one layer don't affect others
4. **Reusability** - ViewModels can be reused with different Views

### 4.3 ViewModel Example

```csharp
// Using CommunityToolkit.Mvvm for less boilerplate
public partial class OrderViewModel : ObservableObject
{
    // [ObservableProperty] generates:
    // - public string Symbol { get; set; }
    // - PropertyChanged notification
    [ObservableProperty]
    private string _symbol = string.Empty;

    [ObservableProperty]
    private int _quantity = 100;

    [ObservableProperty]
    private decimal _price;

    // Calculated property
    public decimal Total => Quantity * Price;

    // [RelayCommand] generates:
    // - public IRelayCommand SubmitCommand { get; }
    [RelayCommand]
    private void Submit()
    {
        // This runs when button is clicked
        Console.WriteLine($"Submitting order: {Quantity} {Symbol} @ {Price}");
    }

    // Command with parameter
    [RelayCommand]
    private void SelectSymbol(string symbol)
    {
        Symbol = symbol;
    }

    // Async command
    [RelayCommand]
    private async Task LoadDataAsync()
    {
        // Async operations
        await Task.Delay(1000);
    }
}
```

**📁 See in project:** `ViewModels/OrderEntryViewModel.cs`

### 4.4 Connecting View to ViewModel

```xml
<!-- Method 1: Set in XAML -->
<Window.DataContext>
    <viewModels:MainViewModel/>
</Window.DataContext>

<!-- Method 2: Set in code-behind -->
<!-- In MainWindow.xaml.cs: -->
<!-- DataContext = new MainViewModel(); -->

<!-- Method 3: Use Dependency Injection -->
<!-- In App.xaml.cs, register services, then resolve -->
```

**📁 See in project:** `MainWindow.xaml` - DataContext binding

---

## 5. Data Binding Deep Dive

### 5.1 Binding Syntax

```xml
<!-- Basic binding -->
<TextBlock Text="{Binding Symbol}"/>

<!-- Binding with formatting -->
<TextBlock Text="{Binding Price, StringFormat=C2}"/>        <!-- $1,234.56 -->
<TextBlock Text="{Binding Date, StringFormat=MM/dd/yyyy}"/> <!-- 03/31/2026 -->
<TextBlock Text="{Binding Percent, StringFormat=P1}"/>      <!-- 12.3% -->

<!-- Binding with fallback -->
<TextBlock Text="{Binding Name, FallbackValue='Unknown'}"/>

<!-- Two-way binding (for inputs) -->
<TextBox Text="{Binding UserInput, Mode=TwoWay, UpdateSourceTrigger=PropertyChanged}"/>

<!-- Binding to element property -->
<Slider x:Name="slider" Minimum="0" Maximum="100"/>
<TextBlock Text="{Binding Value, ElementName=slider}"/>
```

### 5.2 Binding Modes

| Mode | Description |
|------|-------------|
| `OneWay` | Source → Target only (default for most) |
| `TwoWay` | Both directions (default for TextBox) |
| `OneTime` | Once at startup only |
| `OneWayToSource` | Target → Source only |

### 5.3 UpdateSourceTrigger

When does the source update?

| Trigger | Updates When |
|---------|--------------|
| `PropertyChanged` | Every keystroke |
| `LostFocus` | When control loses focus (default) |
| `Explicit` | Only when you call UpdateSource() |

### 5.4 Value Converters

Convert data between ViewModel and View:

```csharp
// Converter class
public class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (bool)value ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return (Visibility)value == Visibility.Visible;
    }
}
```

```xml
<!-- Use in XAML -->
<Window.Resources>
    <converters:BoolToVisibilityConverter x:Key="BoolToVis"/>
</Window.Resources>

<Button Visibility="{Binding IsAdmin, Converter={StaticResource BoolToVis}}"/>
```

**📁 See in project:** `Converters/PnLColorConverter.cs`

### 5.5 Relative Binding

```xml
<!-- Bind to parent's DataContext -->
<DataGrid ItemsSource="{Binding Items}">
    <DataGrid.Columns>
        <DataGridTemplateColumn>
            <DataGridTemplateColumn.CellTemplate>
                <DataTemplate>
                    <!-- Access parent DataGrid's DataContext -->
                    <Button Command="{Binding DataContext.DeleteCommand,
                                      RelativeSource={RelativeSource AncestorType=DataGrid}}"
                            CommandParameter="{Binding}"/>
                </DataTemplate>
            </DataGridTemplateColumn.CellTemplate>
        </DataGridTemplateColumn>
    </DataGrid.Columns>
</DataGrid>
```

**📁 See in project:** `Views/DashboardView.xaml` - Delete button in watchlist

---

## 6. Async Programming

### 6.1 Why Async?

Without async, long operations freeze the UI:
```csharp
// BAD - Blocks UI thread
void LoadData()
{
    var data = DownloadData();  // UI frozen for 5 seconds!
    DisplayData(data);
}

// GOOD - UI stays responsive
async Task LoadDataAsync()
{
    var data = await DownloadDataAsync();  // UI responsive!
    DisplayData(data);
}
```

### 6.2 Async/Await Basics

```csharp
// Method that returns a Task
public async Task<List<Quote>> GetQuotesAsync(string symbol)
{
    // await pauses here until complete, but doesn't block
    var response = await _httpClient.GetAsync($"api/quotes/{symbol}");
    var json = await response.Content.ReadAsStringAsync();
    return JsonSerializer.Deserialize<List<Quote>>(json);
}

// Calling async method
public async Task RefreshAsync()
{
    IsLoading = true;
    try
    {
        var quotes = await GetQuotesAsync("AAPL");
        Quotes = new ObservableCollection<Quote>(quotes);
    }
    catch (Exception ex)
    {
        ErrorMessage = ex.Message;
    }
    finally
    {
        IsLoading = false;
    }
}
```

### 6.3 Common Patterns

```csharp
// Run multiple tasks in parallel
var task1 = GetQuotesAsync("AAPL");
var task2 = GetQuotesAsync("MSFT");
var task3 = GetQuotesAsync("GOOGL");

await Task.WhenAll(task1, task2, task3);

var appleQuotes = task1.Result;
var msftQuotes = task2.Result;

// Timeout
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
try
{
    var data = await GetDataAsync(cts.Token);
}
catch (OperationCanceledException)
{
    // Timed out
}

// Fire and forget (be careful!)
_ = DoSomethingAsync();  // Don't await, but handle exceptions!
```

### 6.4 UI Thread Considerations

```csharp
// IB API callbacks come from background thread
// Must marshal to UI thread to update properties
private void OnPriceUpdate(object? sender, PriceEventArgs e)
{
    // This ensures code runs on UI thread
    Application.Current.Dispatcher.Invoke(() =>
    {
        Price = e.NewPrice;  // Safe to update UI-bound property
    });
}
```

**📁 See in project:** `ViewModels/DashboardViewModel.cs` - `OnTickPriceReceived`

---

## 7. Dependency Injection

### 7.1 What is DI?

Instead of creating dependencies inside a class, inject them:

```csharp
// WITHOUT DI - Hard to test, tightly coupled
public class OrderViewModel
{
    private readonly IBService _ibService = new IBService();  // Creates its own
}

// WITH DI - Flexible, testable
public class OrderViewModel
{
    private readonly IBService _ibService;

    public OrderViewModel(IBService ibService)  // Injected from outside
    {
        _ibService = ibService;
    }
}
```

### 7.2 Setting Up DI

```csharp
// In App.xaml.cs
private void ConfigureServices(IServiceCollection services)
{
    // Singleton - One instance for entire app
    services.AddSingleton<IBService>();

    // Transient - New instance every time requested
    services.AddTransient<OrderViewModel>();

    // Register with interface
    services.AddSingleton<IMarketDataService, IBMarketDataService>();
}

// Getting services
var ibService = App.Services.GetRequiredService<IBService>();
```

**📁 See in project:** `App.xaml.cs` - `ConfigureServices` method

### 7.3 Service Lifetimes

| Lifetime | When to Use |
|----------|-------------|
| Singleton | Services with shared state (connections, caches) |
| Transient | Stateless services, ViewModels |
| Scoped | Per-request (mainly for web apps) |

---

## 8. Interactive Brokers API

### 8.1 API Architecture

```
┌──────────────────┐         ┌──────────────────┐
│  Your App        │◄───────►│  TWS / Gateway   │
│  (AlexTrading)   │  Socket │  (IB Software)   │
└──────────────────┘         └────────┬─────────┘
                                      │
                                      ▼
                             ┌──────────────────┐
                             │  IB Servers      │
                             │  (Market Data)   │
                             └──────────────────┘
```

### 8.2 This Project Uses Official IB API

This project uses the official Interactive Brokers TWS API via NuGet:
- **Package:** `InteractiveBrokers.TwsClient`
- **Namespace:** `IBApi`

The API requires TWS or IB Gateway to be running on your computer.

**Connection Ports:**
| Application | Paper Trading | Live Trading |
|-------------|--------------|--------------|
| TWS | 7497 | 7496 |
| IB Gateway | 4002 | 4001 |

### 8.3 Key Components

**EWrapper Interface** - Receives all callbacks from IB:
```csharp
// Our IBWrapper class implements EWrapper
public class IBWrapper : EWrapper
{
    // Called when price updates come in
    public void tickPrice(int tickerId, int field, double price, TickAttrib attribs)
    {
        // Handle price update
    }

    // Called when connection is acknowledged
    public void nextValidId(int orderId)
    {
        // Ready to place orders
    }
}
```

**📁 See in project:** `IB/IBWrapper.cs`

**EClientSocket** - Sends requests to IB:
```csharp
// Create socket with our wrapper
var wrapper = new IBWrapper();
var signal = new EReaderMonitorSignal();
var client = new EClientSocket(wrapper, signal);

// Connect to TWS/Gateway
client.eConnect("127.0.0.1", 7497, clientId: 1);

// Request market data
var contract = new Contract
{
    Symbol = "AAPL",
    SecType = "STK",
    Exchange = "SMART",
    Currency = "USD"
};
client.reqMktData(requestId, contract, "", false, false, null);
```

**📁 See in project:** `Services/IBService.cs`

### 8.4 Message Processing

The IB API requires a reader thread to process incoming messages:

```csharp
// Start the reader
var reader = new EReader(client, signal);
reader.Start();

// Process messages in background thread
var processingThread = new Thread(() =>
{
    while (client.IsConnected())
    {
        signal.waitForSignal();
        reader.processMsgs();
    }
});
processingThread.Start();
```

### 8.5 Contract Types

| SecType | Description | Example |
|---------|-------------|---------|
| STK | Stock | AAPL, MSFT |
| OPT | Option | AAPL calls/puts |
| FUT | Future | ES (S&P futures) |
| CASH | Forex | EUR.USD |
| IND | Index | SPX |

### 8.6 Order Types

```csharp
var order = new Order
{
    Action = "BUY",           // BUY or SELL
    OrderType = "LMT",        // MKT, LMT, STP, STP_LMT
    TotalQuantity = 100,
    LmtPrice = 175.50,        // For limit orders
    AuxPrice = 170.00         // For stop orders
};
```

### 8.7 Before Running the App

1. **Download and install TWS or IB Gateway** from Interactive Brokers
2. **Enable API connections:**
   - Open TWS → Edit → Global Configuration → API → Settings
   - Check "Enable ActiveX and Socket Clients"
   - Add 127.0.0.1 to "Trusted IPs"
   - Note the socket port (default: 7497 for paper)
3. **Login with your IB credentials**
4. **Run the app and click "Connect to IB"**

### 8.8 Common IB Error Codes

| Code | Meaning |
|------|---------|
| 2104, 2106, 2158 | Informational - data farm connections |
| 200 | No security definition found |
| 354 | Requested market data not subscribed |
| 10197 | No market data during closed market |

**📁 See in project:** `Services/IBService.cs` - Real IB connection implementation

---

## 9. Practice Exercises

### Exercise 1: Add a New Property (Beginner)

**Goal:** Add "Change %" to the watchlist

1. Open `Models/TradingModels.cs`
2. Add to `WatchlistItem`:
   ```csharp
   [ObservableProperty]
   private decimal _previousClose;

   public decimal ChangePercent => PreviousClose != 0
       ? ((LastPrice - PreviousClose) / PreviousClose) * 100
       : 0;
   ```
3. Open `Views/DashboardView.xaml`
4. Add column to DataGrid:
   ```xml
   <DataGridTextColumn Header="Change %"
                       Binding="{Binding ChangePercent, StringFormat=N2}"/>
   ```
5. Run and verify!

### Exercise 2: Add a New View (Intermediate)

**Goal:** Create a Settings view

1. Create `ViewModels/SettingsViewModel.cs`:
   ```csharp
   public partial class SettingsViewModel : ViewModelBase
   {
       [ObservableProperty]
       private string _ibHost = "127.0.0.1";

       [ObservableProperty]
       private int _ibPort = 7497;

       [RelayCommand]
       private void Save()
       {
           // Save settings
       }
   }
   ```

2. Create `Views/SettingsView.xaml`:
   ```xml
   <UserControl ...>
       <StackPanel Margin="20">
           <TextBlock Text="Settings" Style="{StaticResource MaterialDesignHeadline4TextBlock}"/>
           <TextBox Text="{Binding IbHost}" materialDesign:HintAssist.Hint="IB Host"/>
           <TextBox Text="{Binding IbPort}" materialDesign:HintAssist.Hint="IB Port"/>
           <Button Content="Save" Command="{Binding SaveCommand}"/>
       </StackPanel>
   </UserControl>
   ```

3. Register in `App.xaml.cs`:
   ```csharp
   services.AddTransient<SettingsViewModel>();
   ```

4. Add navigation in `MainWindow.xaml` and `MainViewModel.cs`

### Exercise 3: Add Technical Indicator (Advanced)

**Goal:** Add SMA (Simple Moving Average) to chart

1. Create `Services/IndicatorService.cs`:
   ```csharp
   public static class IndicatorService
   {
       public static decimal[] CalculateSMA(decimal[] prices, int period)
       {
           var sma = new decimal[prices.Length];
           for (int i = period - 1; i < prices.Length; i++)
           {
               sma[i] = prices.Skip(i - period + 1).Take(period).Average();
           }
           return sma;
       }
   }
   ```

2. Add SMA series to `ChartViewModel.cs`
3. Update chart to show SMA line

### Exercise 4: Extend IB Integration (Advanced)

**Goal:** Add more IB API features

The app already uses the official IB API. Try extending it:

1. **Add Options Support:**
   - Create options contract with strike, expiry, right (C/P)
   - Display options chain
   - Request options market data

2. **Add Futures Support:**
   - Create futures contract with expiry
   - Handle contract rollover

3. **Add Real-time Bars:**
   - Use `reqRealTimeBars()` for 5-second bars
   - Implement `realtimeBar()` callback in IBWrapper
   - Display on chart

4. **Add News:**
   - Use `reqNewsProviders()` and `reqNewsArticle()`
   - Display headlines in app

---

## 10. Debugging Tips

### 10.1 Setting Breakpoints

- Click in the left margin of code editor
- Or press `F9` on a line
- Conditional breakpoint: Right-click → Add Condition

### 10.2 Debug Windows

During debugging (View → Tool Windows):
- **Locals** - Variables in current scope
- **Watch** - Custom expressions to monitor
- **Call Stack** - How you got here
- **Immediate** - Execute code on the fly

### 10.3 Common Issues

**UI Not Updating?**
- Check binding syntax in XAML
- Verify property raises PropertyChanged
- Use Output window to see binding errors

**NullReferenceException?**
- Check if object was initialized
- Use null conditional operators (`?.`)
- Add null checks

**Async Deadlock?**
- Don't use `.Result` or `.Wait()` in UI code
- Always use `await`
- Check if you're blocking the UI thread

### 10.4 Output Window

Add this to see binding errors:
```xml
<!-- In App.xaml -->
<Application ...>
    <Application.Resources>
        <ResourceDictionary>
            <!-- Existing resources -->
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

Run app and check Output window for "BindingExpression" errors.

---

## 11. Next Steps

### Recommended Learning Path

1. **Week 1-2: C# Basics**
   - Variables, types, classes
   - Collections and LINQ
   - Run the app, explore code

2. **Week 3-4: WPF Fundamentals**
   - Create simple test views
   - Practice layouts
   - Understand data binding

3. **Week 5-6: MVVM Deep Dive**
   - Create new ViewModels
   - Implement commands
   - Practice with exercises

4. **Week 7-8: Advanced Topics**
   - Async programming
   - Dependency injection
   - Real IB API integration

### Resources

**Official Documentation:**
- [C# Documentation](https://docs.microsoft.com/en-us/dotnet/csharp/)
- [WPF Documentation](https://docs.microsoft.com/en-us/dotnet/desktop/wpf/)
- [IB API Documentation](https://interactivebrokers.github.io/tws-api/)

**Video Courses:**
- Microsoft Learn (free)
- Pluralsight WPF courses
- YouTube: "WPF MVVM Tutorial"

**Books:**
- "C# in Depth" by Jon Skeet
- "Pro WPF in C#" by Matthew MacDonald

### Project Ideas

1. **Trade Journal** - Log and analyze your trades
2. **Options Chain Viewer** - Display option strikes and greeks
3. **Alert System** - Price alerts with notifications
4. **Backtester** - Test strategies on historical data
5. **Portfolio Analytics** - Risk metrics, sector allocation

---

## Quick Reference Card

### C# Syntax
```csharp
// Property
public string Name { get; set; }

// Method
public void DoSomething() { }

// Async method
public async Task DoSomethingAsync() { }

// Lambda expression
items.Where(x => x.Price > 100);

// Null handling
var name = user?.Name ?? "Unknown";
```

### XAML Binding
```xml
{Binding PropertyName}
{Binding Property, StringFormat=C2}
{Binding Property, Converter={StaticResource Conv}}
{Binding Path=Property, Mode=TwoWay}
```

### MVVM Commands
```csharp
[RelayCommand]
private void Execute() { }

[RelayCommand]
private async Task ExecuteAsync() { }
```

---

**Happy Learning! 🚀**

Start by running the app, clicking around, and then reading the code to understand how it works. Modify small things first, then gradually take on bigger challenges.
