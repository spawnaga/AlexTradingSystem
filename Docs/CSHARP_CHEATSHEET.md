# C# Quick Reference Cheat Sheet

## Variables & Types

```csharp
// Value Types
int count = 42;
double price = 99.99;
decimal money = 1234.56m;    // Use 'm' suffix for money
bool isActive = true;
char letter = 'A';

// Reference Types
string name = "AAPL";
object anything = "can be anything";

// Nullable Types
int? maybeNull = null;
string? maybeNullString = null;

// Type Inference
var autoType = "compiler figures it out";
var number = 42;  // int
var list = new List<string>();  // List<string>

// Constants
const double PI = 3.14159;
readonly string ConfigValue = GetConfig();  // Set once at runtime
```

## Strings

```csharp
// String basics
string s1 = "Hello";
string s2 = "World";
string combined = s1 + " " + s2;           // "Hello World"
string interpolated = $"{s1} {s2}!";       // "Hello World!"
string verbatim = @"C:\Users\Path";        // No escape needed

// String methods
s1.ToUpper();                              // "HELLO"
s1.ToLower();                              // "hello"
s1.Length;                                 // 5
s1.Contains("ell");                        // true
s1.StartsWith("He");                       // true
s1.Substring(0, 3);                        // "Hel"
s1.Replace("l", "L");                      // "HeLLo"
"  trim  ".Trim();                         // "trim"
"a,b,c".Split(',');                        // ["a", "b", "c"]
string.Join("-", new[] {"a","b","c"});     // "a-b-c"

// Null/Empty checks
string.IsNullOrEmpty(s1);
string.IsNullOrWhiteSpace(s1);
```

## Collections

```csharp
// List - Dynamic array
var list = new List<string>();
list.Add("AAPL");
list.AddRange(new[] { "MSFT", "GOOGL" });
list.Remove("AAPL");
list.RemoveAt(0);
list.Contains("MSFT");
list.IndexOf("MSFT");
list.Count;
list[0];                                   // First element
list.Clear();

// Dictionary - Key/Value pairs
var dict = new Dictionary<string, decimal>();
dict["AAPL"] = 175.50m;
dict.Add("MSFT", 420.00m);
dict.TryGetValue("AAPL", out var price);
dict.ContainsKey("AAPL");
dict.Keys;
dict.Values;

// Array - Fixed size
int[] numbers = new int[5];
int[] initialized = { 1, 2, 3, 4, 5 };
string[] names = new string[] { "a", "b" };

// ObservableCollection - For WPF binding
var observable = new ObservableCollection<Stock>();
observable.Add(new Stock());               // UI auto-updates!
```

## LINQ (Language Integrated Query)

```csharp
var stocks = new List<Stock>();

// Filtering
var expensive = stocks.Where(s => s.Price > 100);
var apple = stocks.FirstOrDefault(s => s.Symbol == "AAPL");
var any = stocks.Any(s => s.Price > 500);
var all = stocks.All(s => s.Price > 0);

// Transforming
var symbols = stocks.Select(s => s.Symbol);
var projected = stocks.Select(s => new { s.Symbol, s.Price });

// Sorting
var sorted = stocks.OrderBy(s => s.Symbol);
var descending = stocks.OrderByDescending(s => s.Price);
var multiSort = stocks.OrderBy(s => s.Sector).ThenBy(s => s.Symbol);

// Aggregating
var count = stocks.Count();
var sum = stocks.Sum(s => s.MarketCap);
var avg = stocks.Average(s => s.Price);
var min = stocks.Min(s => s.Price);
var max = stocks.Max(s => s.Price);

// Grouping
var bySector = stocks.GroupBy(s => s.Sector);

// Chaining
var result = stocks
    .Where(s => s.Price > 100)
    .OrderByDescending(s => s.MarketCap)
    .Take(10)
    .Select(s => s.Symbol)
    .ToList();
```

## Control Flow

```csharp
// If/Else
if (price > 100)
{
    // expensive
}
else if (price > 50)
{
    // medium
}
else
{
    // cheap
}

// Ternary operator
string status = price > 100 ? "High" : "Low";

// Switch expression (modern)
string rating = price switch
{
    > 500 => "Premium",
    > 100 => "High",
    > 50 => "Medium",
    _ => "Low"  // default
};

// Switch statement (classic)
switch (orderType)
{
    case "MKT":
        ExecuteMarket();
        break;
    case "LMT":
        ExecuteLimit();
        break;
    default:
        throw new ArgumentException("Unknown order type");
}

// Loops
for (int i = 0; i < 10; i++) { }
foreach (var stock in stocks) { }
while (condition) { }
do { } while (condition);
```

## Null Handling

```csharp
// Null conditional (?.)
var length = name?.Length;                 // null if name is null
var first = list?.FirstOrDefault();
obj?.Method();                             // Only calls if not null

// Null coalescing (??)
var display = name ?? "Unknown";           // Use "Unknown" if null
var count = list?.Count ?? 0;              // 0 if list is null

// Null coalescing assignment (??=)
name ??= "Default";                        // Assign only if null

// Null forgiving (!)
string notNull = maybeNull!;               // Trust me, it's not null

// Pattern matching for null
if (obj is null) { }
if (obj is not null) { }
```

## Classes

```csharp
// Basic class
public class Stock
{
    // Properties
    public string Symbol { get; set; }
    public decimal Price { get; set; }

    // Constructor
    public Stock(string symbol)
    {
        Symbol = symbol;
    }

    // Method
    public decimal CalculateValue(int quantity)
    {
        return Price * quantity;
    }
}

// Record (immutable data class)
public record StockQuote(string Symbol, decimal Price, DateTime Time);

// Inheritance
public class PreferredStock : Stock
{
    public decimal DividendRate { get; set; }

    public PreferredStock(string symbol) : base(symbol) { }
}

// Interface
public interface IOrderService
{
    Task PlaceOrderAsync(Order order);
    void CancelOrder(int orderId);
}

// Implementation
public class IBOrderService : IOrderService
{
    public async Task PlaceOrderAsync(Order order) { }
    public void CancelOrder(int orderId) { }
}
```

## Async/Await

```csharp
// Async method
public async Task<List<Quote>> GetQuotesAsync()
{
    var response = await _httpClient.GetAsync("api/quotes");
    var json = await response.Content.ReadAsStringAsync();
    return JsonSerializer.Deserialize<List<Quote>>(json);
}

// Calling async
public async Task RefreshAsync()
{
    try
    {
        var quotes = await GetQuotesAsync();
        // Use quotes
    }
    catch (Exception ex)
    {
        // Handle error
    }
}

// Multiple async operations
var task1 = GetQuotesAsync("AAPL");
var task2 = GetQuotesAsync("MSFT");
await Task.WhenAll(task1, task2);

// Async with timeout
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
await DoWorkAsync(cts.Token);
```

## Events & Delegates

```csharp
// Define event
public event EventHandler<PriceChangedEventArgs>? PriceChanged;

// Event args class
public class PriceChangedEventArgs : EventArgs
{
    public string Symbol { get; set; }
    public decimal NewPrice { get; set; }
}

// Raise event
protected void OnPriceChanged(string symbol, decimal price)
{
    PriceChanged?.Invoke(this, new PriceChangedEventArgs
    {
        Symbol = symbol,
        NewPrice = price
    });
}

// Subscribe to event
service.PriceChanged += OnPriceChanged;

// Event handler
private void OnPriceChanged(object? sender, PriceChangedEventArgs e)
{
    Console.WriteLine($"{e.Symbol}: {e.NewPrice}");
}

// Unsubscribe
service.PriceChanged -= OnPriceChanged;
```

## Exception Handling

```csharp
try
{
    var result = RiskyOperation();
}
catch (SpecificException ex)
{
    // Handle specific exception
    Log.Error(ex, "Specific error");
}
catch (Exception ex)
{
    // Handle any exception
    Log.Error(ex, "General error");
    throw;  // Re-throw to preserve stack trace
}
finally
{
    // Always runs (cleanup)
    connection?.Dispose();
}

// Throw exceptions
throw new ArgumentException("Invalid parameter", nameof(parameter));
throw new InvalidOperationException("Cannot do this now");

// Using statement (auto-dispose)
using var connection = new SqlConnection(connString);
// connection automatically disposed at end of scope
```

## Common Patterns

```csharp
// Builder pattern with object initializer
var order = new Order
{
    Symbol = "AAPL",
    Quantity = 100,
    Price = 175.50m
};

// Deconstruction
var (symbol, price) = GetQuote();  // Tuple deconstruction

// Pattern matching
if (obj is Stock stock)
{
    Console.WriteLine(stock.Symbol);
}

// Expression-bodied members
public decimal Total => Quantity * Price;
public override string ToString() => $"{Symbol}: {Price:C}";

// Extension methods
public static class StringExtensions
{
    public static bool IsValidSymbol(this string s)
        => !string.IsNullOrEmpty(s) && s.Length <= 5;
}
// Usage: "AAPL".IsValidSymbol()
```

## File I/O

```csharp
// Read all text
string content = File.ReadAllText("file.txt");
string[] lines = File.ReadAllLines("file.txt");

// Write
File.WriteAllText("file.txt", content);
File.WriteAllLines("file.txt", lines);

// Async versions
var content = await File.ReadAllTextAsync("file.txt");
await File.WriteAllTextAsync("file.txt", content);

// Check existence
if (File.Exists("file.txt")) { }
if (Directory.Exists("folder")) { }
```

## JSON

```csharp
using System.Text.Json;

// Serialize (object to JSON string)
var json = JsonSerializer.Serialize(stock);
var jsonPretty = JsonSerializer.Serialize(stock, new JsonSerializerOptions
{
    WriteIndented = true
});

// Deserialize (JSON string to object)
var stock = JsonSerializer.Deserialize<Stock>(json);
var stocks = JsonSerializer.Deserialize<List<Stock>>(jsonArray);
```
