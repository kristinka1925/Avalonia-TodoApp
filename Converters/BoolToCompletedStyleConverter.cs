using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;


namespace prakt.Converters;

// Конвертер для цвета текста
public class BoolToCompletedStyleConverter : IValueConverter
{
    public static readonly BoolToCompletedStyleConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isCompleted)
        {
            // Если выполнено - серый цвет, иначе - темный
            return isCompleted 
                ? new SolidColorBrush(Color.Parse("#9CA3AF")) 
                : new SolidColorBrush(Color.Parse("#1F2937"));
        }
        return new SolidColorBrush(Color.Parse("#1F2937"));
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

// Конвертер для зачеркивания
public class BoolToStrikethroughConverter : IValueConverter
{
    public static readonly BoolToStrikethroughConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isCompleted && isCompleted)
        {
            // Используем полное имя типа: Avalonia.Media.TextDecorations.Strikethrough
            return Avalonia.Media.TextDecorations.Strikethrough;
        }
        return null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}