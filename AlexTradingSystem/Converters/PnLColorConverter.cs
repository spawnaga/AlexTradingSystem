using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace AlexTradingSystem.Converters;

/// <summary>
/// LEARNING NOTE: Value Converters in WPF
///
/// Converters transform data between the ViewModel and the View.
/// They implement IValueConverter with two methods:
/// - Convert: ViewModel → View (e.g., decimal P&L → color brush)
/// - ConvertBack: View → ViewModel (rarely needed)
///
/// This converter takes a numeric value and returns:
/// - Green for positive (profit)
/// - Red for negative (loss)
/// - Gray for zero
/// </summary>
public class PnLColorConverter : IValueConverter
{
    // Pre-defined brushes for performance (avoid creating new ones each time)
    private static readonly SolidColorBrush PositiveBrush = new(Color.FromRgb(76, 175, 80));   // Green
    private static readonly SolidColorBrush NegativeBrush = new(Color.FromRgb(244, 67, 54));   // Red
    private static readonly SolidColorBrush NeutralBrush = new(Color.FromRgb(158, 158, 158)); // Gray

    static PnLColorConverter()
    {
        // Freeze brushes for better performance (they become read-only)
        PositiveBrush.Freeze();
        NegativeBrush.Freeze();
        NeutralBrush.Freeze();
    }

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        // Handle different numeric types
        var numericValue = value switch
        {
            decimal d => d,
            double d => (decimal)d,
            float f => (decimal)f,
            int i => i,
            long l => l,
            _ => 0m
        };

        // Return appropriate color based on value
        if (numericValue > 0)
            return PositiveBrush;
        if (numericValue < 0)
            return NegativeBrush;
        return NeutralBrush;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

/// <summary>
/// Returns true if value is positive, false otherwise (for DataTriggers)
/// </summary>
public class IsPositiveConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var numericValue = value switch
        {
            decimal d => d,
            double d => (decimal)d,
            float f => (decimal)f,
            int i => i,
            long l => l,
            _ => 0m
        };

        return numericValue >= 0;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
