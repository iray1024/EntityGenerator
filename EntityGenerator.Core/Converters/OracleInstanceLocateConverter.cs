using EntityGenerator.Core.Common;
using EntityGenerator.Core.Connector.Oracle;
using System.Globalization;
using System.Windows.Data;

namespace EntityGenerator.Core.Converters;

internal sealed class OracleInstanceLocateConverter : IValueConverter
{
    private static readonly object _sidEnumValueBox = OracleInstanceLocateMode.Sid;
    private static readonly object _serviceNameEnumValueBox = OracleInstanceLocateMode.ServiceName;

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value?.Equals(_sidEnumValueBox) == true
            ? Int32Boxes.ZeroValueBox
            : Int32Boxes.OneValueBox;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value?.Equals(Int32Boxes.OneValueBox) == true
            ? _serviceNameEnumValueBox
            : _sidEnumValueBox;
    }
}