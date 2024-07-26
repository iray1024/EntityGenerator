using EntityGenerator.Core;
using EntityGenerator.Core.Abstractions;
using EntityGenerator.Core.Framework.Abstractions;
using EntityGenerator.Core.Framework.Attributes;
using EntityGenerator.Settings;
using EntityGenerator.ViewModels;
using EntityGenerator.Views.Pages;
using System.ComponentModel;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using Wpf.Ui;
using Wpf.Ui.Appearance;
using Wpf.Ui.Controls;

namespace EntityGenerator;

[Inject<IWindow>(ResolveServiceType = true)]
public partial class MainWindow : IWindow
{
    public MainWindow(
        MainWindowViewModel viewModel,
        IServiceProvider serviceProvider,
        INavigationService navigationService,
        ISnackbarService snackbarService,
        IContentDialogService contentDialogService,
        ILoaderProvider loaderProvider)
    {
        SystemThemeWatcher.Watch(this);

        ViewModel = viewModel;
        DataContext = this;

        InitializeComponent();

        var settings = AppCore.GetRequiredService<ISettingsService>();
        ApplicationThemeManager.Apply(settings.Settings.Theme, WindowBackdropType.Mica, true);

        navigationService.SetNavigationControl(NavigationView);
        snackbarService.SetSnackbarPresenter(SnackbarPresenter);
        contentDialogService.SetDialogHost(RootContentDialog);
        loaderProvider.SetLoader(Loader, 160, 0);

        NavigationView.SetServiceProvider(serviceProvider);

        ApplicationThemeManager.Changed += OnThemeChanged;

        RenderOptions.ProcessRenderMode = RenderMode.Default;
    }

    public MainWindowViewModel ViewModel { get; set; } = null!;

    private void OnNavigating(NavigationView sender, NavigatingCancelEventArgs args)
    {
        var pageType = args.Page.GetType();

        NavigationView.HeaderVisibility =
            pageType != typeof(DatabasePage) &&
            pageType != typeof(SettingsPage)
                ? Visibility.Collapsed
                : Visibility.Visible;

        if (pageType == typeof(DatabasePage))
        {
            ProcessUpdateWithoutNavigated();
        }
    }

    private async void OnNavigationSelectionChanged(object sender, RoutedEventArgs e)
    {
        if (sender is not NavigationView navigationView)
        {
            return;
        }

        PageHeader.Text = navigationView.SelectedItem?.Content.ToString();

        await ProcessConnectionNavigation(navigationView);
    }

    private void OnThemeChanged(ApplicationTheme currentApplicationTheme, Color systemAccent)
    {
        ApplyNavigationMenuIcons();
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        ApplyNavigationMenuIcons();
    }

    private void OnClosing(object sender, CancelEventArgs e)
    {
        Application.Current.Shutdown();
    }

    private void ApplyNavigationMenuIcons()
    {
        foreach (var item in NavigationView.MenuItems)
        {
            if (item is NavigationViewItem vItem)
            {

            }
        }
    }

    private static async Task ProcessConnectionNavigation(NavigationView navigationView)
    {
        if (navigationView.SelectedItem?.TargetPageType == typeof(DatabasePage))
        {
            var settingsService = AppCore.GetRequiredService<ISettingsService>();

            var tag = navigationView.SelectedItem.TargetPageTag;

            if (tag.StartsWith("_connection_"))
            {
                var page = AppCore.GetRequiredService<DatabasePage>();
                var id = tag[12..];

                var connection = settingsService.Settings.Connections.FirstOrDefault(x => x.Id == id);

                if (connection is not null)
                {
                    page.ViewModel.Connection = connection;
                    page.ViewModel.Schemas.Clear();
                    page.ViewModel.Tables.Clear();

                    await Application.Current.Dispatcher.InvokeAsync(async () =>
                    {
                        await page.ViewModel.LoadSchemasAsync();
                    });
                }
            }
        }
    }

    private static void ProcessUpdateWithoutNavigated()
    {
        var settingsService = AppCore.GetRequiredService<ISettingsService>();
        var page = AppCore.GetRequiredService<DatabasePage>();
    }
}