using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace prakt.Converters;

public class ThemeIconConverter : IValueConverter
{
    public static readonly ThemeIconConverter Instance = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        // Если value = true (темная тема), возвращаем солнце ☀️
        // Если value = false (светлая тема), возвращаем луну 🌙
        if (value is bool isDark)
        {
            return isDark ? "☀️" : "🌙";
        }
        return "🌙";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}