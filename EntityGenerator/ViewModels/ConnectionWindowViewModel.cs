using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EntityGenerator.Core;
using EntityGenerator.Core.Connector;
using EntityGenerator.Core.Connector.Abstractions;
using EntityGenerator.Core.Framework.Abstractions;
using EntityGenerator.Core.Models;
using EntityGenerator.Settings;
using System.Windows.Controls;
using System.Windows.Media;
using Wpf.Ui;

namespace EntityGenerator.ViewModels;

public partial class ConnectionWindowViewModel : ObservableObject
{
    private readonly ISettingsService _settingsService;

    [ObservableProperty]
    private IEnumerable<ConnectorModel> _connectors;

    #region 处理响应式布局的属性
    [ObservableProperty]
    private double _logoMaxWidth = 128;

    [ObservableProperty]
    private RectangleGeometry _logoRectClip = new(new(0, 0, 128, 128), 6, 6);
    #endregion

    public ConnectionWindowViewModel(
        ISettingsService settingsService)
    {
        _settingsService = settingsService;

        _connectors = ConnectorRegister.GetRegistedDatabaseProvider();
    }

    public bool EditStatus { get; set; } = false;

    public event EventHandler<EventArgs>? PreviousStepTriggered;
    public event EventHandler<EventArgs>? SavedConnection;

    public void SetPresenter(ConnectorModel model, ContentPresenter presenter)
    {
        var connectionPanelProvider = AppCore.GetRequiredKeyedService<IConnectionPanelProvider>(model.DbType);

        connectionPanelProvider.SetPresenter(presenter, model.Connection);
    }

    [RelayCommand]
    private async Task ConnectTest(ContentPresenter presenter)
    {
        if (presenter.Content is IConnectionPanel panel)
        {
            var connection = panel.GetConnection();

            if (CheckArgument(connection))
            {
                var connector = AppCore.GetRequiredKeyedService<IConnector>(connection.DbType);

                try
                {
                    AppCore.Loading();

                    var result = await Task.Run(() => connector.TestAsync(connection));

                    var messageBox = new Wpf.Ui.Controls.MessageBox
                    {
                        Title = "新增连接",
                        Content = !string.IsNullOrWhiteSpace(result) ? $"状态: 连接成功\n服务器: {result}" : "状态: 连接失败",
                        CloseButtonText = "确定"
                    };

                    await messageBox.ShowDialogAsync(true);
                }
                catch
                {
                    throw;
                }
                finally
                {
                    AppCore.Loaded();
                }
            }
        }
    }

    [RelayCommand]
    private void PreviousStep()
    {
        PreviousStepTriggered?.Invoke(this, EventArgs.Empty);
    }

    [RelayCommand]
    private void SaveConnection(ContentPresenter presenter)
    {
        if (presenter.Content is IConnectionPanel panel)
        {
            var connection = panel.GetConnection();

            if (CheckArgument(connection))
            {
                if (!EditStatus)
                {
                    var menuManager = AppCore.GetRequiredService<INavigationMenuManager>();

                    _settingsService.Settings.Connections.Add(connection);
                    _settingsService.Save();

                    var menuItem = menuManager.NewConnectionMenuItem(connection);

                    var nav = AppCore.GetRequiredService<INavigationService>().GetNavigationControl();

                    nav.MenuItems.Add(menuItem);
                }
                else
                {
                    _settingsService.Save();
                }

                SavedConnection?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    private static bool CheckArgument(IConnection connection)
    {
        if (string.IsNullOrWhiteSpace(connection.Username) ||
                string.IsNullOrWhiteSpace(connection.Password) ||
                string.IsNullOrWhiteSpace(connection.Database))
        {
            var messageBox = new Wpf.Ui.Controls.MessageBox
            {
                Title = "新增连接",
                Content = "请将信息填写完整",
                CloseButtonText = "确定"
            };

            messageBox.ShowDialogAsync(true);

            return false;
        }

        return true;
    }
}