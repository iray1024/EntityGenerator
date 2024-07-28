namespace EntityGenerator.Core.Generator.Metadata;

public class GenerateMetadata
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

    public TableMetadata TableMetadata { get; set; } = null!;
}