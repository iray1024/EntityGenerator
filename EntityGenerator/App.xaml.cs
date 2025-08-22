using EntityGenerator.Core;
using EntityGenerator.Core.Common;
using EntityGenerator.Core.Connector;
using EntityGenerator.Core.Framework.Abstractions;
using EntityGenerator.Core.Generator.Options;
using EntityGenerator.Services;
using EntityGenerator.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using Wpf.Ui;
using Wpf.Ui.Extensions;

namespace EntityGenerator;

public partial class App : Application
{
    private static readonly IHost _host = Host.CreateDefaultBuilder()
        .ConfigureAppConfiguration(c =>
        {
            c.SetBasePath(AppContext.BaseDirectory);
        })
        .ConfigureServices((_, services) =>
        {
            services.AddHostedService<ApplicationHostService>();

            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<ISnackbarService, SnackbarService>();
            services.AddSingleton<IContentDialogService, ContentDialogService>();

            services.AddFrameworkCore();

            services.AddOptions<GenerateOptions>()
                .Configure<ISettingsService, IServiceProvider>((options, settings, provider) =>
                {
                    options.DatabaseDriverProviderType = settings.Settings.GenerateOptions.DatabaseDriverProviderType;
                    options.Namespace = settings.Settings.GenerateOptions.Namespace;
                    options.Suffix = settings.Settings.GenerateOptions.Suffix;
                    options.BaseClass = settings.Settings.GenerateOptions.BaseClass;
                    options.Interfaces = settings.Settings.GenerateOptions.Interfaces;
                    options.Usings = settings.Settings.GenerateOptions.Usings;
                    options.OutputPath = settings.Settings.GenerateOptions.OutputPath;
                });

            services.Register(SqlSugar.DbType.Oracle, (ImageSource)Current.Resources["Oracle"]);
            services.Register(SqlSugar.DbType.PostgreSQL, (ImageSource)Current.Resources["PostgreSQL"]);

            services.AddTransientFromNamespace("EntityGenerator.Views", AppCore.Assembly);
            services.AddTransientFromNamespace("EntityGenerator.ViewModels", AppCore.Assembly);
        })
        .Build();

    public static ISnackbarService Snackbar { get; } = new Lazy<ISnackbarService>(_host.Services.GetRequiredService<ISnackbarService>).Value;

    public static new MainWindow MainWindow => (MainWindow)AppCore.GetRequiredService<IWindow>();

    protected override async void OnStartup(StartupEventArgs e)
    {
        Thread.CurrentThread.CurrentUICulture = Thread.CurrentThread.CurrentCulture;

        AppCore.UseServiceProvider(_host.Services);

        _ = AppCore.GetRequiredService<ISettingsService>();

        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

        await Task.Run(WordSegmentor.LoadAsync);

        _host.Start();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        AppCore.Exit();

        _host.StopAsync().Wait();

        _host.Dispose();
    }

    private async void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        e.Handled = true;

        await ShowException(e.Exception);
    }

    private async void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        await ShowException(e.ExceptionObject as Exception);
    }

    private static async Task ShowException(Exception? ex)
    {
        var loader = AppCore.GetRequiredService<ILoaderProvider>();

        if (loader.IsLoading)
        {
            loader.Loaded();
        }

        if (ex?.Source is "Wpf.Ui")
        {
            return;
        }

        var dialogService = AppCore.GetService<IContentDialogService>();

        if (dialogService is not null)
        {
            await Current.Dispatcher.InvokeAsync(async () =>
            {
                await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
                {
                    Title = "异常",
                    Content = $"{ex?.Message}",
                    CloseButtonText = "关闭"
                }, AppCore.StoppingToken);
            });
        }
    }
}