using System.Windows.Controls;

namespace EntityGenerator.Core.Connector.Abstractions;

/// <summary>
/// 数据库连接面板的提供程序
/// </summary>
public interface IConnectionPanelProvider
{
    /// <summary>
    /// 设置数据库连接配置面板在哪个 <see cref="ContentPresenter"/> 中展示
    /// </summary>
    /// <returns></returns>
    void SetPresenter(ContentPresenter presenter, IConnection? connection);
}