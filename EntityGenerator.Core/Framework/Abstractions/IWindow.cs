using System.Windows;

namespace EntityGenerator.Core.Framework.Abstractions;

public interface IWindow
{
    event RoutedEventHandler Loaded;

    void Show();
}