using System.Collections.ObjectModel;

namespace EntityGenerator.Core.Generator.Options;

/// <summary>
/// 生成配置类
/// </summary>
public class GenerateOptions
{
    /// <summary>
    /// 选择的数据库驱动提供程序类型
    /// </summary>
    public DatabaseDriverProviderType SelectedProviderType { get; set; } = DatabaseDriverProviderType.SqlSugar;

    /// <summary>
    /// 配置明细
    /// </summary>
    public ObservableCollection<GenerateOptionsItem> Options { get; set; } = [];
}