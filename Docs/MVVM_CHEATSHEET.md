# MVVM Pattern Quick Reference

## The MVVM Pattern

```
┌─────────────────────────────────────────────────────────────────┐
│                           VIEW                                   │
│  ┌─────────────────────────────────────────────────────────┐   │
│  │  XAML Files (*.xaml)                                     │   │
│  │  • UI Elements (Buttons, TextBoxes, Grids)              │   │
│  │  • Data Binding to ViewModel                            │   │
│  │  • No business logic                                    │   │
│  └─────────────────────────────────────────────────────────┘   │
└───────────────────────────┬─────────────────────────────────────┘
                            │ {Binding}
                            ▼
┌─────────────────────────────────────────────────────────────────┐
│                        VIEWMODEL                                 │
│  ┌─────────────────────────────────────────────────────────┐   │
│  │  C# Classes (*ViewModel.cs)                              │   │
│  │  • Properties for data display                          │   │
│  │  • Commands for user actions                            │   │
│  │  • INotifyPropertyChanged                               │   │
│  │  • Presentation logic                                   │   │
│  └─────────────────────────────────────────────────────────┘   │
└───────────────────────────┬─────────────────────────────────────┘
                            │ Uses
                            ▼
┌─────────────────────────────────────────────────────────────────┐
│                          MODEL                                   │
│  ┌─────────────────────────────────────────────────────────┐   │
│  │  C# Classes                                              │   │
│  │  • Data classes (Stock, Order, Position)                │   │
│  │  • Services (IBService, DataService)                    │   │
│  │  • Business logic                                       │   │
│  │  • Data access                                          │   │
│  └─────────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────────┘
```

## ViewModel with CommunityToolkit.Mvvm

### Basic ViewModel Structure

```csharp
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MyApp.ViewModels;

// 'partial' is required for source generators
public partial class OrderViewModel : ObservableObject
{
    // ═══════════════════════════════════════════════════════════
    // PROPERTIES - Data that the View displays/edits
    // ═══════════════════════════════════════════════════════════

    // [ObservableProperty] auto-generates:
    // - public string Symbol { get; set; }
    // - PropertyChanged notification
    // - partial method OnSymbolChanged(string value)
    [ObservableProperty]
    private string _symbol = string.Empty;

    [ObservableProperty]
    private int _quantity = 100;

    [ObservableProperty]
    private decimal _price;

    [ObservableProperty]
    private bool _isLoading;

    // ═══════════════════════════════════════════════════════════
    // COMPUTED PROPERTIES - Calculated from other properties
    // ═══════════════════════════════════════════════════════════

    // Regular property (not observable)
    public decimal Total => Quantity * Price;

    // To notify when Total changes, call OnPropertyChanged
    partial void OnQuantityChanged(int value)
    {
        OnPropertyChanged(nameof(Total));
    }

    partial void OnPriceChanged(decimal value)
    {
        OnPropertyChanged(nameof(Total));
    }

    // ═══════════════════════════════════════════════════════════
    // COMMANDS - Actions triggered by user
    // ═══════════════════════════════════════════════════════════

    // [RelayCommand] auto-generates:
    // - public IRelayCommand SubmitCommand { get; }
    [RelayCommand]
    private void Submit()
    {
        Console.WriteLine($"Order: {Quantity} {Symbol} @ {Price}");
    }

    // Async command
    [RelayCommand]
    private async Task LoadDataAsync()
    {
        IsLoading = true;
        try
        {
            // Load data...
            await Task.Delay(1000);
        }
        finally
        {
            IsLoading = false;
        }
    }

    // Command with parameter
    [RelayCommand]
    private void SelectSymbol(string symbol)
    {
        Symbol = symbol;
    }

    // Command with CanExecute
    [RelayCommand(CanExecute = nameof(CanSubmit))]
    private void SubmitWithValidation()
    {
        // Only called when CanSubmit returns true
    }

    private bool CanSubmit()
    {
        return !string.IsNullOrEmpty(Symbol) && Quantity > 0;
    }
}
```

### Connecting View to ViewModel

**Method 1: Direct in XAML**
```xml
<Window x:Class="MyApp.MainWindow"
        xmlns:vm="clr-namespace:MyApp.ViewModels">
    <Window.DataContext>
        <vm:MainViewModel/>
    </Window.DataContext>

    <StackPanel>
        <TextBox Text="{Binding Symbol}"/>
        <Button Content="Submit" Command="{Binding SubmitCommand}"/>
    </StackPanel>
</Window>
```

**Method 2: With Dependency Injection**
```csharp
// In App.xaml.cs
public partial class App : Application
{
    public static IServiceProvider Services { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        var services = new ServiceCollection();

        // Register services
        services.AddSingleton<IBService>();

        // Register ViewModels
        services.AddSingleton<MainViewModel>();
        services.AddTransient<OrderViewModel>();

        Services = services.BuildServiceProvider();
        base.OnStartup(e);
    }
}

// In ViewModel
public partial class OrderViewModel : ObservableObject
{
    private readonly IBService _ibService;

    public OrderViewModel()
    {
        _ibService = App.Services.GetRequiredService<IBService>();
    }
}
```

**Method 3: ViewModel Locator Pattern**
```csharp
// ViewModelLocator.cs
public class ViewModelLocator
{
    public MainViewModel Main => App.Services.GetRequiredService<MainViewModel>();
    public OrderViewModel Order => App.Services.GetRequiredService<OrderViewModel>();
}

// In App.xaml
<Application.Resources>
    <local:ViewModelLocator x:Key="Locator"/>
</Application.Resources>

// In View
<Window DataContext="{Binding Main, Source={StaticResource Locator}}">
```

## ObservableCollection

```csharp
public partial class WatchlistViewModel : ObservableObject
{
    // ObservableCollection notifies UI when items added/removed
    public ObservableCollection<Stock> Stocks { get; } = new();

    [RelayCommand]
    private void AddStock(string symbol)
    {
        Stocks.Add(new Stock { Symbol = symbol });
        // UI automatically updates!
    }

    [RelayCommand]
    private void RemoveStock(Stock stock)
    {
        Stocks.Remove(stock);
        // UI automatically updates!
    }

    [RelayCommand]
    private void ClearAll()
    {
        Stocks.Clear();
    }
}
```

In XAML:
```xml
<ListBox ItemsSource="{Binding Stocks}">
    <ListBox.ItemTemplate>
        <DataTemplate>
            <StackPanel Orientation="Horizontal">
                <TextBlock Text="{Binding Symbol}"/>
                <Button Content="X"
                        Command="{Binding DataContext.RemoveStockCommand,
                                  RelativeSource={RelativeSource AncestorType=ListBox}}"
                        CommandParameter="{Binding}"/>
            </StackPanel>
        </DataTemplate>
    </ListBox.ItemTemplate>
</ListBox>
```

## Navigation Pattern

```csharp
public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableObject? _currentViewModel;

    [RelayCommand]
    private void NavigateTo(string destination)
    {
        CurrentViewModel = destination switch
        {
            "Home" => App.Services.GetRequiredService<HomeViewModel>(),
            "Settings" => App.Services.GetRequiredService<SettingsViewModel>(),
            "Orders" => App.Services.GetRequiredService<OrderViewModel>(),
            _ => CurrentViewModel
        };
    }

    public MainViewModel()
    {
        // Start with Home
        NavigateTo("Home");
    }
}
```

In XAML:
```xml
<Window>
    <DockPanel>
        <!-- Navigation buttons -->
        <StackPanel DockPanel.Dock="Left" Width="200">
            <Button Content="Home" Command="{Binding NavigateToCommand}" CommandParameter="Home"/>
            <Button Content="Settings" Command="{Binding NavigateToCommand}" CommandParameter="Settings"/>
            <Button Content="Orders" Command="{Binding NavigateToCommand}" CommandParameter="Orders"/>
        </StackPanel>

        <!-- Content area - automatically shows correct view -->
        <ContentControl Content="{Binding CurrentViewModel}">
            <ContentControl.Resources>
                <DataTemplate DataType="{x:Type vm:HomeViewModel}">
                    <views:HomeView/>
                </DataTemplate>
                <DataTemplate DataType="{x:Type vm:SettingsViewModel}">
                    <views:SettingsView/>
                </DataTemplate>
                <DataTemplate DataType="{x:Type vm:OrderViewModel}">
                    <views:OrderView/>
                </DataTemplate>
            </ContentControl.Resources>
        </ContentControl>
    </DockPanel>
</Window>
```

## Messaging (ViewModel to ViewModel Communication)

```csharp
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.Mvvm.Messaging.Messages;

// Define message
public class StockSelectedMessage : ValueChangedMessage<Stock>
{
    public StockSelectedMessage(Stock stock) : base(stock) { }
}

// Send message
public partial class WatchlistViewModel : ObservableObject
{
    [RelayCommand]
    private void SelectStock(Stock stock)
    {
        WeakReferenceMessenger.Default.Send(new StockSelectedMessage(stock));
    }
}

// Receive message
public partial class ChartViewModel : ObservableObject, IRecipient<StockSelectedMessage>
{
    public ChartViewModel()
    {
        WeakReferenceMessenger.Default.Register(this);
    }

    public void Receive(StockSelectedMessage message)
    {
        var selectedStock = message.Value;
        LoadChart(selectedStock.Symbol);
    }
}
```

## Validation

```csharp
using System.ComponentModel.DataAnnotations;

public partial class OrderViewModel : ObservableValidator  // Note: ObservableValidator
{
    [ObservableProperty]
    [Required(ErrorMessage = "Symbol is required")]
    [MinLength(1, ErrorMessage = "Symbol must be at least 1 character")]
    [MaxLength(5, ErrorMessage = "Symbol must be 5 characters or less")]
    private string _symbol = string.Empty;

    [ObservableProperty]
    [Range(1, 10000, ErrorMessage = "Quantity must be between 1 and 10,000")]
    private int _quantity;

    [RelayCommand]
    private void Submit()
    {
        ValidateAllProperties();

        if (HasErrors)
        {
            // Show errors
            var errors = GetErrors();
            return;
        }

        // Proceed with submission
    }
}
```

In XAML:
```xml
<TextBox Text="{Binding Symbol, ValidatesOnDataErrors=True}"/>
<TextBlock Text="{Binding (Validation.Errors)[0].ErrorContent, ElementName=symbolTextBox}"
           Foreground="Red"
           Visibility="{Binding (Validation.HasError), ElementName=symbolTextBox,
                        Converter={StaticResource BoolToVisibility}}"/>
```

## Best Practices

### DO:
- Keep ViewModels independent of UI framework
- Use ObservableCollection for lists bound to UI
- Use async commands for long-running operations
- Inject dependencies through constructor
- Keep business logic in Services/Models, not ViewModels

### DON'T:
- Reference Views from ViewModels
- Use MessageBox.Show() directly in ViewModel
- Put complex business logic in ViewModel
- Create tight coupling between ViewModels

### Testing ViewModels
```csharp
[TestMethod]
public void Submit_ValidOrder_AddsToList()
{
    // Arrange
    var vm = new OrderViewModel();
    vm.Symbol = "AAPL";
    vm.Quantity = 100;
    vm.Price = 175.50m;

    // Act
    vm.SubmitCommand.Execute(null);

    // Assert
    Assert.AreEqual(17550m, vm.Total);
}
```

## Quick Reference

| What | How |
|------|-----|
| Create property | `[ObservableProperty] private string _name;` |
| Create command | `[RelayCommand] private void DoSomething() { }` |
| Async command | `[RelayCommand] private async Task DoAsync() { }` |
| Command parameter | `[RelayCommand] private void Do(Item item) { }` |
| CanExecute | `[RelayCommand(CanExecute = nameof(CanDo))]` |
| Notify property changed | `OnPropertyChanged(nameof(PropertyName));` |
| Property changed callback | `partial void OnNameChanged(string value) { }` |
| Observable list | `public ObservableCollection<T> Items { get; } = new();` |
