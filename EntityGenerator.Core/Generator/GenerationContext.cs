using EntityGenerator.Core.Generator.Metadata;

namespace EntityGenerator.Core.Generator;

/// <summary>
/// 生成上下文
/// </summary>
public class GenerationContext
{
    /// <summary>
    /// 实体命名空间
    /// </summary>
    public string? Namespace { get; set; }

    /// <summary>
    /// 实体后缀名
    /// </summary>
    public string? Suffix { get; set; }

    /// <summary>
    /// 实体基类
    /// </summary>
    public string? BaseClass { get; set; }

    /// <summary>
    /// 实体继承的接口
    /// </summary>
    public ICollection<string> Interfaces { get; set; } = [];

    /// <summary>
    /// 实体需要using的命名空间
    /// </summary>
    public ICollection<string> Usings { get; set; } = [];

    /// <summary>
    /// 表元数据
    /// </summary>
    public TableMetadata TableMetadata { get; set; } = null!;
}