namespace MBAApp.Converters;

// Convierte un número a string formateado (para precios, cantidades, etc.)
public class NumberToStringConverter : IValueConverter
{
    public string Format { get; set; } = "N2";

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is double doubleValue)
        {
            return doubleValue.ToString(Format, culture);
        }
        if (value is decimal decimalValue)
        {
            return decimalValue.ToString(Format, culture);
        }
        if (value is int intValue)
        {
            return intValue.ToString(Format, culture);
        }
        return null;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string stringValue && double.TryParse(stringValue, NumberStyles.Any, culture, out double result))
        {
            return result;
        }
        return 0;
    }
}
