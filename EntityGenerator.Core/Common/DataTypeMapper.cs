namespace EntityGenerator.Core.Common;

/// <summary>
/// 支持关键字的数据类型映射
/// </summary>
internal static class DataTypeMapper
{
    public static string Map(string dataType)
    {
        return dataType switch
        {
            "Boolean" => "bool",
            "Char" => "char",
            "SByte" => "sbyte",
            "Byte" => "byte",
            "Int16" => "short",
            "Int32" => "int",
            "Int64" => "long",
            "UInt16" => "ushort",
            "UInt32" => "uint",
            "UInt64" => "ulong",
            "Decimal" => "decimal",
            "Single" => "float",
            "Double" => "double",
            "String" => "string",
            _ => dataType
        };
    }
}