using System.Windows;

namespace EntityGenerator.Core.Abstractions;

public interface IWindow
{
    event RoutedEventHandler Loaded;

    void Show();
}