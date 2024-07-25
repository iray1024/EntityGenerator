using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace EntityGenerator.Core.Framework.Utils;

public static class ElementHelper
{
    public static void TraverseControlsAndSetNoneFocusable(DependencyObject root)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);

            if (child is Control control)
            {
                if (control.Name == "AutoSuggest")
                {
                    continue;
                }

                control.IsTabStop = false;
            }

            TraverseControlsAndSetNoneFocusable(child);
        }
    }

    public static T FindVisualChild<T>(DependencyObject container)
        where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(container); i++)
        {
            var child = VisualTreeHelper.GetChild(container, i);

            if (child is not null)
            {
                if (child is T tChild)
                {
                    return tChild;
                }
                else
                {
                    var childOfChild = FindVisualChild<T>(child);

                    if (childOfChild != null)
                    {
                        return childOfChild;
                    }
                }
            }
        }

        return null!;
    }

    public static T? FindParent<T>(DependencyObject reference)
        where T : FrameworkElement
    {
        var target = VisualTreeHelper.GetParent(reference);

        return target is not null && target.DependencyObjectType.SystemType != typeof(T)
            ? FindParent<T>(target)
            : target is not null ? (T)target : null;
    }

    public static ScrollViewer? GetScrollViewer(DependencyObject d)
    {
        if (d is ScrollViewer)
        {
            return d as ScrollViewer;
        }

        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(d); i++)
        {
            var child = VisualTreeHelper.GetChild(d, i);
            var result = GetScrollViewer(child);

            if (result is not null)
            {
                return result;
            }
        }

        return null;
    }

    public static bool IsWindowOpen<T>()
        where T : class
    {
        foreach (var window in Application.Current.Windows)
        {
            if (window is T and Window { IsLoaded: true, Visibility: Visibility.Visible })
            {
                return true;
            }
        }

        return false;
    }
}
