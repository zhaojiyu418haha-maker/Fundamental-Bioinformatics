using System.Globalization;
using Microsoft.Maui.Graphics;

namespace DotAndGame.Converters;

/// <summary>把 "#E74C3C" 这样的颜色字符串转成 MAUI 的 Color。</summary>
public class HexToColorConverter : IValueConverter
{
    public object Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        if (value is string hex && !string.IsNullOrWhiteSpace(hex))
        {
            return Color.FromArgb(hex);
        }

        return Colors.Transparent;
    }

    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}