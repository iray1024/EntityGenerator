using EntityGenerator.Core.Connector.Abstractions;
using EntityGenerator.Core.Framework.Abstractions;
using EntityGenerator.Core.Framework.Attributes;
using EntityGenerator.Settings;
using EntityGenerator.Views.Pages;
using System.Windows.Controls;
using Wpf.Ui.Controls;

namespace EntityGenerator.Impl;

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

    public NavigationViewItem NewConnectionMenuItem(IConnection connection)
    {
        var navViewItem = new NavigationViewItem(connection.Database, typeof(DatabasePage))
        {
            TargetPageTag = $"_connection_{connection.Id}",
            InfoBadge = new InfoBadge()
            {
                Value = "Oracle",
                Severity = InfoBadgeSeverity.Critical
            }
        };

        navViewItem.ContextMenu = new ContextMenu();
        navViewItem.ContextMenu.Items.Add(new Wpf.Ui.Controls.MenuItem
        {
            Header = "删除连接",
            Command = _commandBinding.RemoveConnectionCommand,
            CommandParameter = connection.Id
        });

        return navViewItem;
    }
}