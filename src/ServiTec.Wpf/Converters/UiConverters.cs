using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using ServiTec.Domain.Enums;

namespace ServiTec.Wpf.Converters;

public sealed class StringNotEmptyToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is string s && !string.IsNullOrWhiteSpace(s)
            ? Visibility.Visible
            : Visibility.Collapsed;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => Binding.DoNothing;
}

public sealed class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => Binding.DoNothing;
}

public sealed class BoolToSiNoConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true ? "Sí" : "No";

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => Binding.DoNothing;
}

public sealed class PrioridadToBrushConverter : IValueConverter
{
    private static readonly Brush CriticaBrush = new SolidColorBrush(Color.FromRgb(220, 38, 38));
    private static readonly Brush AltaBrush = new SolidColorBrush(Color.FromRgb(234, 88, 12));
    private static readonly Brush MediaBrush = new SolidColorBrush(Color.FromRgb(202, 138, 4));
    private static readonly Brush BajaBrush = new SolidColorBrush(Color.FromRgb(100, 116, 139));

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is PrioridadOrden p
            ? p switch
            {
                PrioridadOrden.Critica => CriticaBrush,
                PrioridadOrden.Alta => AltaBrush,
                PrioridadOrden.Media => MediaBrush,
                _ => BajaBrush
            }
            : BajaBrush;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => Binding.DoNothing;
}

public sealed class EstadoToBrushConverter : IValueConverter
{
    private static readonly Brush AbiertaBrush = new SolidColorBrush(Color.FromRgb(2, 132, 199));
    private static readonly Brush AsignadaBrush = new SolidColorBrush(Color.FromRgb(124, 58, 237));
    private static readonly Brush EnProcesoBrush = new SolidColorBrush(Color.FromRgb(217, 119, 6));
    private static readonly Brush CerradaBrush = new SolidColorBrush(Color.FromRgb(22, 163, 74));

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is EstadoOrden e
            ? e switch
            {
                EstadoOrden.Abierta => AbiertaBrush,
                EstadoOrden.Asignada => AsignadaBrush,
                EstadoOrden.EnProceso => EnProcesoBrush,
                EstadoOrden.Cerrada => CerradaBrush,
                _ => AbiertaBrush
            }
            : AbiertaBrush;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => Binding.DoNothing;
}

public sealed class ActiveSectionToBrushConverter : IValueConverter
{
    private static readonly Brush ActiveBg = new SolidColorBrush(Color.FromRgb(2, 132, 199));
    private static readonly Brush InactiveBg = Brushes.Transparent;

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => string.Equals(value as string, parameter as string, StringComparison.OrdinalIgnoreCase)
            ? ActiveBg
            : InactiveBg;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => Binding.DoNothing;
}
