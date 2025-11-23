namespace MBAApp.Converters;

// Convierte DateTime a string formateado
public class DateTimeToStringConverter : IValueConverter
{
    public string Format { get; set; } = "dd/MM/yyyy";

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is DateTime dateTime)
        {
            return dateTime.ToString(Format, culture);
        }
        return null;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string stringValue && DateTime.TryParse(stringValue, culture, DateTimeStyles.None, out DateTime result))
        {
            return result;
        }
        return DateTime.MinValue;
    }
}
