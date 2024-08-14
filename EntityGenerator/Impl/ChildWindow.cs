using EntityGenerator.Core;
using EntityGenerator.Core.Framework.Abstractions;
using Wpf.Ui;
using Wpf.Ui.Controls;

namespace EntityGenerator.Impl;

public class ChildWindow : FluentWindow
{
    private readonly ISnackbarService _snackbarService;
    private readonly IContentDialogService _contentDialogService;
    private readonly ILoaderProvider _loaderProvider;

    public ChildWindow(
        ISnackbarService snackbarService,
        IContentDialogService contentDialogService,
        ILoaderProvider loaderProvider)
    {
        _snackbarService = snackbarService;
        _contentDialogService = contentDialogService;
        _loaderProvider = loaderProvider;

        Closed += OnChildWindowClosed;
    }

    private void OnChildWindowClosed(object? sender, EventArgs e)
    {
        var mainWnd = (MainWindow)AppCore.MainWindow;

        if (mainWnd is not null)
        {
            _snackbarService.SetSnackbarPresenter(mainWnd.SnackbarPresenter);
            _contentDialogService.SetDialogHost(mainWnd.RootContentDialog);
            _loaderProvider.SetLoader(mainWnd.Loader, 160, 0);

            mainWnd.Activate();
        }
    }
}