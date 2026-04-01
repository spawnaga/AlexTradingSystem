using System.Windows;

namespace AlexTradingSystem;

/// <summary>
/// LEARNING NOTE: MainWindow.xaml.cs is the "code-behind" for MainWindow.xaml
///
/// In MVVM pattern, we try to keep code-behind minimal. Most logic goes in ViewModels.
/// The code-behind is mainly for:
/// - Window-specific events (Loaded, Closing)
/// - Things that can't be done in XAML (some animations, focus management)
///
/// Notice this class is 'partial' - the other part is generated from XAML.
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // LEARNING NOTE: InitializeComponent() is auto-generated
        // It loads and parses the XAML, creating all the UI elements
    }
}
