using EntityGenerator.Core.Common;
using System.Globalization;
using System.Windows.Data;

namespace EntityGenerator.Converters;

public class ListNotEmptyConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value?.Equals(Int32Boxes.ZeroValueBox) == false
            ? BooleanBoxes.TrueBox
            : BooleanBoxes.FalseBox;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}