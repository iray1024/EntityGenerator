using CommunityToolkit.Mvvm.ComponentModel;
using EntityGenerator.Core;
using EntityGenerator.Core.Framework.Abstractions;
using EntityGenerator.Core.Framework.Attributes;
using EntityGenerator.Settings;
using EntityGenerator.Views.Pages;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using Wpf.Ui;
using Wpf.Ui.Controls;

namespace EntityGenerator.ViewModels;

[Inject]
public partial class MainWindowViewModel : ObservableObject
{
    private readonly ILoaderProvider _loaderProvider;
    private readonly INavigationService _navigationService;
    private static readonly RectangleGeometry _defaultClipSetting = new(new Rect(0, 0, 24, 24), 4, 4);

    public MainWindowViewModel(INavigationService navigationService)
    {
        ProcessCollectionMenu();

        _loaderProvider = AppCore.GetRequiredService<ILoaderProvider>();
        _navigationService = navigationService;
    }

    [ObservableProperty]
    private ObservableCollection<object> _connections =
    [

    ];

    [ObservableProperty]
    private ICollection<object> _footerMenuItems =
    [
        new NavigationViewItem("设置", SymbolRegular.Settings24, typeof(SettingsPage))
    ];

    private void ProcessCollectionMenu()
    {
        var commandBindings = AppCore.GetRequiredService<ICommandBinding>();
        var settingsService = AppCore.GetRequiredService<ISettingsService>();
        var navMenuManager = AppCore.GetRequiredService<INavigationMenuManager>();

        var newConnectionMenuItem = new NavigationViewItem()
        {
            Name = "新建连接",
            IsMenuElement = false,
            Content = "新建连接+",
            TargetPageTag = "NewConnection",
            Command = commandBindings.AddConnectionCommand
        };

        Connections.Add(newConnectionMenuItem);

        foreach (var item in settingsService.Settings.Connections.OrderBy(x => x.Sort))
        {
            var navViewItem = navMenuManager.NewConnectionMenuItem(item);

            Connections.Add(navViewItem);
        }
    }
}