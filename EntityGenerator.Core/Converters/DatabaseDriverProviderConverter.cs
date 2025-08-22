using EntityGenerator.Core.Generator.Options;
using System.Globalization;
using System.Windows.Data;

namespace EntityGenerator.Core.Converters;

public sealed class DatabaseDriverProviderConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is DatabaseDriverProviderType providerType)
        {
            return providerType switch
            {
                DatabaseDriverProviderType.SqlSugar => "SqlSugar",
                DatabaseDriverProviderType.EntityFrameworkCore => "EntityFramework Core",
                _ => throw new NotImplementedException()
            };
        }

        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}