using CommunityToolkit.Mvvm.Input;
using EntityGenerator.Core;
using EntityGenerator.Core.Framework.Abstractions;
using EntityGenerator.Core.Framework.Attributes;
using EntityGenerator.Settings;
using EntityGenerator.Views.Windows;
using System.Windows;
using Wpf.Ui;

namespace EntityGenerator.Impl;

[Inject<ICommandBinding>]
internal partial class CommandBinding : ICommandBinding
{
    private readonly ISettingsService _settingsService;

    public CommandBinding(ISettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    [RelayCommand]
    private static void AddConnection()
    {
        foreach (var window in Application.Current.Windows)
        {
            if (window is ConnectionWindow instance)
            {
                instance.Focus();

                return;
            }
        }

        var connectionWindow = new ConnectionWindow();
        connectionWindow.Owner = AppCore.MainWindow;

        connectionWindow.Show();
    }

    [RelayCommand]
    private void RemoveConnection(string id)
    {
        var connection = _settingsService.Settings.Connections.FirstOrDefault(x => x.Id == id);

        if (connection is not null)
        {
            _settingsService.Settings.Connections.Remove(connection);
            _settingsService.Save();

            var nav = AppCore.GetRequiredService<INavigationService>().GetNavigationControl();

            if (nav is not null)
            {
                Wpf.Ui.Controls.NavigationViewItem? remove = null;
                foreach (var item in nav.MenuItems)
                {
                    if (item is Wpf.Ui.Controls.NavigationViewItem navItem &&
                        navItem.TargetPageTag == $"_connection_{id}")
                    {
                        remove = navItem;
                    }
                }

                if (remove is not null)
                {
                    nav.MenuItems.Remove(remove);
                }
            }
        }
    }
}