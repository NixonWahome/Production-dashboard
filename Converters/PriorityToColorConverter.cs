using System.Globalization;
using ProductivityDashboard.Models;

namespace ProductivityDashboard.Converters;

public class PriorityToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is Priority priority)
        {
            return priority switch
            {
                Priority.Low => Color.FromArgb("#68d391"),
                Priority.Medium => Color.FromArgb("#f6ad55"),
                Priority.High => Color.FromArgb("#fc8181"),
                Priority.Critical => Color.FromArgb("#e53e3e"),
                _ => Color.FromArgb("#a0aec0")
            };
        }
        return Color.FromArgb("#a0aec0");
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}