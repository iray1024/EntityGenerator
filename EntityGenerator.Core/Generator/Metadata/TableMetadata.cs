namespace EntityGenerator.Core.Generator.Metadata;

/// <summary>
/// 表元数据
/// </summary>
public class TableMetadata
{
    /// <summary>
    /// 表名
    /// </summary>
    public string TableName { get; set; } = null!;

    /// <summary>
    /// 模式名
    /// </summary>
    public string Schema { get; set; } = null!;

    /// <summary>
    /// 描述
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// 是否为视图
    /// </summary>
    public bool IsView { get; set; }

    /// <summary>
    /// 列元数据
    /// </summary>
    public ColumnMetadata[] Columns { get; set; } = [];
}