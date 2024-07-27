using System.Globalization;
using System.Net;
using System.Windows.Data;

namespace EntityGenerator.Core.Converters;

internal sealed class IPAddressConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is IPAddress ipAddress)
        {
            return ipAddress == IPAddress.Loopback 
                ? "localhost" 
                : ipAddress.ToString();
        }

        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string ipString)
        {
            if (ipString is "127.0.0.1")
            {
                return IPAddress.Loopback;
            }

            if (IPAddress.TryParse(ipString, out var ipAddress))
            {
                return ipAddress;
            }
        }

        return value;
    }
}