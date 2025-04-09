using EntityGenerator.Core.Generator.Metadata;

namespace EntityGenerator.Core.Extensions;

public static class DefaultValueMapExtensions
{
    private static readonly Dictionary<string, string> _builtinFunctionMap = new(StringComparer.OrdinalIgnoreCase)
    {
        { "SYSDATE", "DateTime.Now" },
        { "SYSTIMESTAMP", "DateTime.Now" },
        { "USER", "Environment.UserName" },
        { "UID", "Environment.UserName" },
        { "USERENV('LANGUAGE')", "CultureInfo.CurrentCulture.Name" },
        { "USERENV('SESSIONID')", "Environment.TickCount" }
    };

    public static string GetDefaultValue(this ColumnMetadata metadata)
    {
        var originalValue = metadata.DefaultValue!.Trim();

        if (_builtinFunctionMap.TryGetValue(originalValue, out var value))
        {
            return value;
        }

        if (metadata.DataType is "long")
        {
            return $"{originalValue}L";
        }

        if (metadata.DataType is "decimal")
        {
            return $"{originalValue}M";
        }

        if (metadata.DataType is "float")
        {
            return $"{originalValue}F";
        }

        if (metadata.DataType is "double")
        {
            return $"{originalValue}D";
        }

        return originalValue;
    }
}