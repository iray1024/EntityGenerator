using EntityGenerator.Core;
using EntityGenerator.Core.Connector.Abstractions;
using EntityGenerator.Core.Framework.Abstractions;
using EntityGenerator.Core.Models;
using EntityGenerator.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Wpf.Ui;

namespace EntityGenerator.Views.Windows;

public partial class ConnectionWindow
{
    public ConnectionWindow(
        ISnackbarService snackbarService,
        IContentDialogService contentDialogService,
        ILoaderProvider loaderProvider,
        IConnection? connection = null)
        : base(snackbarService, contentDialogService, loaderProvider)
    {
        ViewModel = AppCore.GetRequiredService<ConnectionWindowViewModel>();
        DataContext = this;
        ViewModel.EditStatus = EditStatus = connection is not null;

        InitializeComponent();

        if (connection is not null)
        {
            SetDatabaseConfigPresenter(new ConnectorModel
            {
                DbType = connection.DbType,
                Connection = connection
            });
        }

        ViewModel.PreviousStepTriggered += OnPreviousStepTriggered;
        ViewModel.SavedConnection += OnSavedConnection;
    }

    public ConnectionWindowViewModel ViewModel { get; set; }

    /// <summary>
    /// 设置是否处于编辑连接状态
    /// </summary>
    public bool EditStatus { get; private set; }

    private void OnDbMouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (sender is Grid grid)
        {
            if (grid.DataContext is ConnectorModel model)
            {
                SetDatabaseConfigPresenter(model);
            }
        }
    }

    private void OnPreviousStepTriggered(object? sender, EventArgs e)
    {
        ConnectorList.Visibility = Visibility.Visible;
        ConnectionPanel.Visibility = Visibility.Collapsed;
        ConnectionPanel.Content = null;

        PreviousStepButton.IsEnabled = false;
        SaveConnectionButton.IsEnabled = false;
        ConnectTestButton.IsEnabled = false;
    }

    private void OnSavedConnection(object? sender, EventArgs e)
    {
        Close();
    }

    private void SetDatabaseConfigPresenter(ConnectorModel model)
    {
        ViewModel.SetPresenter(model, ConnectionPanel);

        ConnectorList.Visibility = Visibility.Collapsed;
        ConnectionPanel.Visibility = Visibility.Visible;

        PreviousStepButton.IsEnabled = true;
        SaveConnectionButton.IsEnabled = true;
        ConnectTestButton.IsEnabled = true;
    }

    #region UI    
    private void OnMouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
    {
        if (sender is Wpf.Ui.Controls.Image logo)
        {
            var center = (int)ViewModel.LogoMaxWidth >> 1;

            var transform = new ScaleTransform()
            {
                CenterX = center,
                CenterY = center
            };

            logo.RenderTransform = transform;

            var animationX = new DoubleAnimation
            {
                To = 1.2,
                Duration = TimeSpan.FromMilliseconds(500),
                EasingFunction = new QuadraticEase()
            };

            var animationY = new DoubleAnimation
            {
                To = 1.2,
                Duration = TimeSpan.FromMilliseconds(500),
                EasingFunction = new QuadraticEase()
            };

            transform.BeginAnimation(ScaleTransform.ScaleXProperty, animationX);
            transform.BeginAnimation(ScaleTransform.ScaleYProperty, animationY);
        }
    }

    private void OnMouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
    {
        if (ViewModel is null)
        {
            return;
        }

        if (sender is Wpf.Ui.Controls.Image cover)
        {
            var center = (int)ViewModel.LogoMaxWidth >> 1;

            var transform = new ScaleTransform()
            {
                CenterX = center,
                CenterY = center
            };
            cover.RenderTransform = transform;

            var animationX = new DoubleAnimation
            {
                From = 1.2,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(500),
                EasingFunction = new QuadraticEase()
            };

            var animationY = new DoubleAnimation
            {
                From = 1.2,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(500),
                EasingFunction = new QuadraticEase()
            };

            transform.BeginAnimation(ScaleTransform.ScaleXProperty, animationX);
            transform.BeginAnimation(ScaleTransform.ScaleYProperty, animationY);
        }
    }

    private void OnSizeChanged(object sender, SizeChangedEventArgs e)
    {
        Resize(e.NewSize.Width);
    }

    private void Resize(double newWidth)
    {
        var factor = (newWidth + 500) / SystemParameters.PrimaryScreenWidth;

        var panelWidth = ((newWidth - 90) / 5) - (100 * Math.Min(factor, 1));

        ViewModel.LogoMaxWidth = panelWidth + (75 * Math.Min(1, factor));
        ViewModel.LogoRectClip = new RectangleGeometry(new Rect(0, 0, ViewModel.LogoMaxWidth, ViewModel.LogoMaxWidth), 6, 6);

    }
    #endregion

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        AppCore.MainWindow.SizeChanged += OnSizeChanged;

        var currentWindowWidth = AppCore.MainWindow.ActualWidth;

        Resize(currentWindowWidth);
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        AppCore.MainWindow.SizeChanged -= OnSizeChanged;        
    }
}