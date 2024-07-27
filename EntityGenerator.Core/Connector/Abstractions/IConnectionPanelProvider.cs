using System.Windows.Controls;

namespace EntityGenerator.Core.Connector.Abstractions;

/// <summary>
/// 数据库连接面板的提供程序
/// </summary>
public interface IConnectionPanelProvider
{
    /// <summary>
    /// 设置对应的数据库连接面板
    /// </summary>
    /// <returns></returns>
    void SetPresenter(ContentPresenter presenter);
}