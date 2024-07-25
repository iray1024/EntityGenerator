using CommunityToolkit.Mvvm.ComponentModel;
using EntityGenerator.Abstractions;
using EntityGenerator.Core;
using EntityGenerator.Core.Abstractions;
using EntityGenerator.Core.Framework.Abstractions;
using EntityGenerator.Core.Framework.Attributes;
using EntityGenerator.Views.Pages;
using System.Collections.ObjectModel;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Wpf.Ui;
using Wpf.Ui.Controls;
using MenuItem = Wpf.Ui.Controls.MenuItem;

namespace EntityGenerator.ViewModels;

[Inject]
public partial class MainWindowViewModel : ObservableObject
{
    private readonly ILoaderProvider _loaderProvider;
    private readonly INavigationService _navigationService;

    public MainWindowViewModel(INavigationService navigationService)
    {
        var plugins = AppCore.GetServices<INavigationMenuPlugin>();

        foreach (var plugin in plugins)
        {
            foreach (var item in plugin.Connections)
            {
                Connections.Add(item);
            }
        }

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

    private void ProcessPlaylistMenu()
    {
        var commandBindings = AppCore.GetRequiredService<ICommandBinding>();
        var connectionProvider = AppCore.GetRequiredService<IConnectionListProvider>();

        var newConnectionMenuItem = new NavigationViewItem()
        {
            Name = "新建连接",
            IsMenuElement = false,
            Content = "新建连接+",
            TargetPageTag = "Connection",
            Command = commandBindings.AddConnectionCommand
        };

        Connections.Add(newConnectionMenuItem);

        foreach (var item in connectionProvider.Connections.OrderBy(x => x.Database))
        {
            var navViewItem = new NavigationViewItem(item.Name, typeof(DatabasePage))
            {
                TargetPageTag = $"_playlist_{item.Id}",
            };

            var coverItem = item.Audios.FirstOrDefault();

            if (coverItem is not null)
            {
                if (coverItem.IsVirualWebSource)
                {
                    var cover = !string.IsNullOrEmpty(coverItem.CoverUri)
                        ? ImageSourceFactory.CreateWebSource(coverItem.CoverUri)
                        : (ImageSource)Application.Current.Resources["AlbumFallback"];

                    navViewItem.Icon = new ImageIcon()
                    {
                        Source = cover,
                        Width = 24,
                        Height = 24,
                    };
                }
                else
                {
                    navViewItem.Icon = new ImageIcon()
                    {
                        Source = coverItem.Cover,
                        Width = 24,
                        Height = 24
                    };
                }

                if (navViewItem.Icon is not null)
                {
                    navViewItem.Icon.Clip = _defaultClipSetting;
                }
            }

            MenuItems.Add(navViewItem);
        }
    }
}