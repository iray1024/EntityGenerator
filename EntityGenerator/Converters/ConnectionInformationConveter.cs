using EntityGenerator.Core.Connector.Abstractions;
using System.Globalization;
using System.Windows.Data;

namespace EntityGenerator.Converters;

public sealed class ConnectionInformationConveter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is IConnection connection)
        {
            return $"{connection.Username}@{connection.Host}:{connection.Port}/{connection.Database}";
        }

        return "未知";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}