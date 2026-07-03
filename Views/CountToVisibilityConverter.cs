using System; 
using System.Globalization; 
using Avalonia.Data.Converters; 

namespace AppChistes; 

/*
 * Convertidor que transforma un valor entero en un valor booleano.
 * 
 * Si el valor es 0, devuelve true; de lo contrario, devuelve false.
 */
 
public class CountToVisibilityConverter : IValueConverter
{
    public object ? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int count)
        return count == 0; 
        return false; 
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    => throw new NotImplementedException(); 
}