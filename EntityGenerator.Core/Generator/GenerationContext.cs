using EntityGenerator.Core.Generator.Metadata;
using EntityGenerator.Core.Generator.Options;
using System.Diagnostics.Contracts;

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

    public string? EntityConfigurationNamespace { get; set; }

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

        var targetOptions = generateOptions.Options.FirstOrDefault(x => x.DatabaseDriverProviderType == generateOptions.SelectedProviderType);

        Contract.Assert(targetOptions is not null);

        context.Namespace = targetOptions.Namespace;
        context.EntityConfigurationNamespace = (targetOptions as EntityframeworkCoreGenerateOptionsItem)?.EntityConfigurationNamespace;
        context.Suffix = targetOptions.Suffix;
        context.BaseClass = targetOptions.BaseClass;
        context.Interfaces = targetOptions.Interfaces;
        context.Usings = targetOptions.Usings;
        context.OutputPath = targetOptions.OutputPath;

        return context;
    }
}