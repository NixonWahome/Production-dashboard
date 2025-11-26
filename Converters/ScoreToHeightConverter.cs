using System.Globalization;

namespace ProductivityDashboard.Converters;

public class ScoreToHeightConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is double score)
        {
            // Convert score (0-100) to height (0-60)
            return Math.Max(10, score * 0.6);
        }
        return 30;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}