using EntityGenerator.Core.Connector.Abstractions;
using Wpf.Ui.Controls;

namespace EntityGenerator.Core.Framework.Abstractions;

/// <summary>
/// Navigation View的菜单管理器
/// </summary>
public interface INavigationMenuManager
{
    /// <summary>
    /// 生成一个连接对象的菜单项
    /// </summary>
    /// <param name="connection"></param>
    /// <returns></returns>
    NavigationViewItem NewConnectionMenuItem(IConnection connection);
}