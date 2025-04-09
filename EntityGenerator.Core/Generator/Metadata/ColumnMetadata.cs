namespace EntityGenerator.Core.Generator.Metadata;

/// <summary>
/// 列元数据
/// </summary>
public class ColumnMetadata
{
    /// <summary>
    /// 所属表
    /// </summary>
    public TableMetadata Table { get; set; } = null!;

    /// <summary>
    /// 列名
    /// </summary>
    public string ColumnName { get; set; } = null!;

    /// <summary>
    /// 描述
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 是否为主键
    /// </summary>
    public bool IsPrimaryKey { get; set; }

    /// <summary>
    /// 是否为自增列
    /// </summary>
    public bool IsIdentity { get; set; }

    /// <summary>
    /// 是否可空
    /// </summary>
    public bool IsNullable { get; set; }

    /// <summary>
    /// 是否为Json列
    /// </summary>
    public bool IsJson { get; set; }

    /// <summary>
    /// 类型名称
    /// </summary>
    public string DataType { get; set; } = null!;

    /// <summary>
    /// 默认值
    /// </summary>
    public string? DefaultValue { get; set; }
}