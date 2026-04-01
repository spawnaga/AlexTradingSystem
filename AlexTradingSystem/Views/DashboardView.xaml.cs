using System.Windows.Controls;

namespace AlexTradingSystem.Views;

/// <summary>
/// LEARNING NOTE: Code-behind for DashboardView
///
/// In MVVM, we keep code-behind minimal.
/// The ViewModel handles the logic, XAML handles the UI.
/// </summary>
public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();
    }
}
