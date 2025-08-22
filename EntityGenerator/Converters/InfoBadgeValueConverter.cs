using System.Globalization;
using System.Windows.Data;

namespace EntityGenerator.Converters;

internal sealed class InfoBadgeValueConverter : IValueConverter
{
    private static readonly CompositeFormat _badgeContentFormat = CompositeFormat.Parse(" {0} ");

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return string.Format(null, _badgeContentFormat, value);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}