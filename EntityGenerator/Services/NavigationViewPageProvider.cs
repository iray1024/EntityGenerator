using EntityGenerator.Core;
using EntityGenerator.Core.Framework.Attributes;
using Wpf.Ui.Abstractions;

namespace EntityGenerator.Services;

[Inject<INavigationViewPageProvider>]
internal sealed class NavigationViewPageProvider : INavigationViewPageProvider
{
    public object? GetPage(Type pageType)
    {
        return AppCore.GetService(pageType);
    }
}