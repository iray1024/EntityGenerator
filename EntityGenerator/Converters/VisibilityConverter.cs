using EntityGenerator.Core.Common;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace EntityGenerator.Converters;

public sealed class VisibilityConverter : IValueConverter
{
    private static readonly object _visibleEnumValueBox = Visibility.Visible;
    private static readonly object _hiddenEnumValueBox = Visibility.Hidden;

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value?.Equals(BooleanBoxes.TrueBox) == true ? _hiddenEnumValueBox : _visibleEnumValueBox;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}