using EntityGenerator.Core.Framework.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel;
using System.Reflection;
using System.Windows;

namespace EntityGenerator.Core;

public static class AppCore
{
    private static readonly CancellationTokenSource _cancellationTokenSource = new();

    public static IServiceProvider ServiceProvider { get; private set; } = default!;
    public static CancellationToken StoppingToken => _cancellationTokenSource.Token;
    public static Assembly Assembly => Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();
    public static Window MainWindow => Application.Current is not null
        ? Application.Current.MainWindow
        : null!;

    public static T GetRequiredService<T>()
        where T : class
    {
        Thread.Sleep(1000);
        return ServiceProvider.GetRequiredService<T>();
    }

    public static T GetRequiredKeyedService<T>(object? serviceKey)
         where T : notnull
    {
        return ServiceProvider.GetRequiredKeyedService<T>(serviceKey);
    }

    public static T? GetService<T>()
        where T : class
    {
        return ServiceProvider.GetService<T>();
    }

    public static object? GetService(Type type)
    {
        return ServiceProvider.GetService(type);
    }

    public static IEnumerable<T> GetServices<T>()
        where T : class
    {
        return ServiceProvider.GetServices<T>();
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    public static void UseServiceProvider(in IServiceProvider serviceProvider)
    {
        ServiceProvider = serviceProvider;
    }

    public static void Loading()
    {
        Application.Current.Dispatcher.Invoke(() => GetRequiredService<ILoaderProvider>().Loading());
    }

    public static void Loaded()
    {
        Application.Current.Dispatcher.Invoke(() => GetRequiredService<ILoaderProvider>().Loaded());
    }

    public static void Exit()
    {
        _cancellationTokenSource.Cancel();
        _cancellationTokenSource.Dispose();
    }
}