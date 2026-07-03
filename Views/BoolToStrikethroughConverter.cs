using System; 
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace AppChistes; 

/*
 * Convertidor que transforma un valor booleano en una decoración de texto.
 * 
 * Si el valor es true, se aplica la decoración de tachado (Strikethrough).
 * Si el valor es false, no se aplica ninguna decoración.
 */
 
public class BoolToStrikethroughConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isDone && isDone)
        {
            return TextDecorations.Strikethrough;
        }
        return null; 
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}