using EntityGenerator.Core.Generator.Metadata;

namespace EntityGenerator.Core.Generator;

/// <summary>
/// 生成上下文
/// </summary>
public sealed class GenerationContext
{
    /// <summary>
    /// 统一不走构造函数，通过从DI容器中获取 <see cref="GenerateOptions"/> 来构造上下文
    /// </summary>
    private GenerationContext() { }

    /// <summary>
    /// 表元数据
    /// </summary>
    public TableMetadata TableMetadata { get; set; } = null!;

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
    /// 输出路径
    /// </summary>
    public string OutputPath { get; set; } = null!;

    public static GenerationContext FromOptions(GenerateOptions generateOptions, TableMetadata tableMetadata)
    {
        var context = new GenerationContext();

        context.TableMetadata = tableMetadata;
        context.Namespace = generateOptions.Namespace;
        context.Suffix = generateOptions.Suffix;
        context.BaseClass = generateOptions.BaseClass;
        context.Interfaces = generateOptions.Interfaces;
        context.Usings = generateOptions.Usings;
        context.OutputPath = generateOptions.OutputPath;

        return context;
    }

    public string Raw(string content)
    {
        return content;
    }
}