using System.Globalization;

namespace Belchikov_453501.UI.ValueConverters;

public class AmountToColorValueConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int amount)
            return amount < 8 ? Colors.LightCoral : Colors.AntiqueWhite;
        throw new ArgumentException();
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}