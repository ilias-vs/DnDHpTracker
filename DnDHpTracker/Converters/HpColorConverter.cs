using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace DnDHpTracker.Converters;

/// <summary>
/// Maps an HP fraction (0..1+) to a status colour: green → amber → red.
/// </summary>
public sealed class HpColorConverter : IValueConverter
{
    private static readonly Brush High = Freeze(Color.FromRgb(0x34, 0xD3, 0x99));
    private static readonly Brush Medium = Freeze(Color.FromRgb(0xFB, 0xBF, 0x24));
    private static readonly Brush Low = Freeze(Color.FromRgb(0xF8, 0x71, 0x71));

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        double percent = value is double d ? d : 0;
        if (percent <= 0.25)
            return Low;
        if (percent <= 0.5)
            return Medium;
        return High;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();

    private static Brush Freeze(Color color)
    {
        var brush = new SolidColorBrush(color);
        brush.Freeze();
        return brush;
    }
}