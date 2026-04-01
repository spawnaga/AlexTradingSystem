using CommunityToolkit.Mvvm.ComponentModel;

namespace AlexTradingSystem.ViewModels;

/// <summary>
/// LEARNING NOTE: ViewModelBase is the foundation for all ViewModels
///
/// Key MVVM concepts:
///
/// 1. INotifyPropertyChanged - When a property changes, the UI needs to know.
///    This interface provides the PropertyChanged event that WPF listens to.
///
/// 2. ObservableObject (from CommunityToolkit.Mvvm) - Implements INotifyPropertyChanged
///    for us, so we don't have to write boilerplate code.
///
/// 3. [ObservableProperty] attribute - Auto-generates property with change notification.
///    When you write: [ObservableProperty] private string _name;
///    It generates: public string Name { get; set; } with PropertyChanged notifications
///
/// Why inherit from ObservableObject?
/// - Automatic property change notifications
/// - Less boilerplate code
/// - Built-in support for commands with [RelayCommand]
/// </summary>
public abstract class ViewModelBase : ObservableObject
{
    // All ViewModels inherit from this base class.
    // The CommunityToolkit.Mvvm does the heavy lifting.

    // You can add common functionality here that all ViewModels need.
    // For example:
    // - IsLoading property for loading indicators
    // - Error handling
    // - Common navigation methods
}
