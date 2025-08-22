using System.IO;

namespace EntityGenerator.Core.Generator.Configuration;

/// <summary>
/// 生成器配置
/// </summary>
public class EntityGeneratorConfiguration
{
    /// <summary>
    /// 命名空间
    /// </summary>
    public string Namespace { get; set; } = null!;

    /// <summary>
    /// 继承的基类
    /// </summary>
    public string? BaseClass { get; set; }

    /// <summary>
    /// 实体名称的后缀
    /// </summary>
    public string? EntitySuffix { get; set; }

    /// <summary>
    /// 实现的接口
    /// </summary>
    public HashSet<string> Interfaces { get; set; } = [];

    /// <summary>
    /// 生成文件的输出路径
    /// </summary>
    public string OutputPath { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "entities");
}