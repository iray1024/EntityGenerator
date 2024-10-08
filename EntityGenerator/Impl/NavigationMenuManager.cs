using EntityGenerator.Core.Connector.Abstractions;
using EntityGenerator.Core.Framework.Abstractions;
using EntityGenerator.Core.Framework.Attributes;
using EntityGenerator.Settings;
using EntityGenerator.Views.Pages;
using System.Windows.Controls;
using Wpf.Ui.Controls;

namespace EntityGenerator.Impl;

/// <summary>
/// Navigation View的菜单管理器
/// </summary>
[Inject<INavigationMenuManager>]
internal class NavigationMenuManager : INavigationMenuManager
{
    private readonly ISettingsService _settingsService;
    private readonly ICommandBinding _commandBinding;

    public NavigationMenuManager(
        ISettingsService settingsService,
        ICommandBinding commandBinding)
    {
        _settingsService = settingsService;
        _commandBinding = commandBinding;
    }

    /// <summary>
    /// 生成一个连接对象的菜单项
    /// </summary>
    /// <param name="connection"></param>
    /// <returns></returns>
    public NavigationViewItem NewConnectionMenuItem(IConnection connection)
    {
        var navViewItem = new NavigationViewItem(connection.Database, typeof(DatabasePage))
        {
            TargetPageTag = $"_connection_{connection.Id}",
            InfoBadge = new InfoBadge()
            {
                Value = $" {connection.Username} ",
                Severity = InfoBadgeSeverity.Critical
            }
        };

        navViewItem.ContextMenu = new ContextMenu();
        navViewItem.ContextMenu.Items.Add(new Wpf.Ui.Controls.MenuItem
        {
            Header = "编辑连接",
            Command = _commandBinding.EditConnectionCommand,
            CommandParameter = connection.Id
        });
        navViewItem.ContextMenu.Items.Add(new Wpf.Ui.Controls.MenuItem
        {
            Header = "删除连接",
            Command = _commandBinding.RemoveConnectionCommand,
            CommandParameter = connection.Id
        });

        return navViewItem;
    }
}