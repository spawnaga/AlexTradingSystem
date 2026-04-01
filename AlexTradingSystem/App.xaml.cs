using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using AlexTradingSystem.Services;
using AlexTradingSystem.ViewModels;

namespace AlexTradingSystem;

/// <summary>
/// LEARNING NOTE: App.xaml.cs is the code-behind for App.xaml
///
/// Key concepts demonstrated here:
/// 1. Dependency Injection (DI) - Creates and manages object lifetimes
/// 2. Service Provider pattern - Central place to get services
/// 3. Logging setup with Serilog
///
/// Why DI? Instead of creating objects with 'new', we register them here
/// and let the DI container create them. This makes testing easier and
/// reduces tight coupling between classes.
/// </summary>
public partial class App : Application
{
    /// <summary>
    /// ServiceProvider gives us access to all registered services.
    /// It's static so any part of the app can access it.
    /// </summary>
    public static IServiceProvider Services { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Configure logging first so we can log startup issues
        ConfigureLogging();

        Log.Information("AlexTradingSystem starting up...");

        // Setup Dependency Injection
        var services = new ServiceCollection();
        ConfigureServices(services);
        Services = services.BuildServiceProvider();

        Log.Information("Services configured successfully");
    }

    private void ConfigureLogging()
    {
        // LEARNING NOTE: Serilog is a popular logging library
        // - Logs go to both console (for debugging) and file (for history)
        // - Rolling file means a new file each day, keeping last 7 days
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.Console()
            .WriteTo.File(
                path: "logs/alextrading-.log",
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 7)
            .CreateLogger();
    }

    private void ConfigureServices(IServiceCollection services)
    {
        // LEARNING NOTE: Service lifetimes:
        // - Singleton: One instance for entire app lifetime (use for services that hold state)
        // - Transient: New instance every time requested (use for stateless services)
        // - Scoped: One instance per scope (more relevant for web apps)

        // Register the IB connection service as Singleton (we want ONE connection)
        services.AddSingleton<IBService>();

        // Register ViewModels
        // MainViewModel is singleton because there's only one main window
        services.AddSingleton<MainViewModel>();
        services.AddTransient<DashboardViewModel>();
        services.AddTransient<ChartViewModel>();
        services.AddTransient<OrderEntryViewModel>();
        services.AddTransient<PositionsViewModel>();
        services.AddTransient<AccountViewModel>();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Log.Information("AlexTradingSystem shutting down...");

        // Clean up IB connection on exit
        if (Services.GetService<IBService>() is { } ibService)
        {
            ibService.Disconnect();
        }

        Log.CloseAndFlush();
        base.OnExit(e);
    }
}
