using System.IO;
using System.Runtime.CompilerServices;

namespace EntityGenerator.Core.Generator.Options;

public class GenerateOptionsItem
{
    /// <summary>
    /// 数据库驱动提供程序类型
    /// </summary>
    public DatabaseDriverProviderType DatabaseDriverProviderType { get; set; } = DatabaseDriverProviderType.SqlSugar;

    /// <summary>
    /// 实体命名空间
    /// </summary>
    public string Namespace { get; set; } = string.Empty;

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

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static GenerateOptionsItem Create(DatabaseDriverProviderType driverProviderType)
    {
        return driverProviderType switch
        {
            DatabaseDriverProviderType.SqlSugar => new GenerateOptionsItem() { OutputPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "entities") },
            DatabaseDriverProviderType.EntityFrameworkCore => new EntityframeworkCoreGenerateOptionsItem() { OutputPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "entities") },
            _ => throw new NotImplementedException(),
        };
    }
}

public sealed class EntityframeworkCoreGenerateOptionsItem : GenerateOptionsItem
{
    /// <summary>
    /// 实体配置命名空间
    /// </summary>
    public string EntityConfigurationNamespace { get; set; } = string.Empty;
}