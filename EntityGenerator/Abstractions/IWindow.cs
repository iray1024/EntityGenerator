using System.Windows;

namespace EntityGenerator.Abstractions;

public interface IWindow
{
    event RoutedEventHandler Loaded;

    void Show();
}