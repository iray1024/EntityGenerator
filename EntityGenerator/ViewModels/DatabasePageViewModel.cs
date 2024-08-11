using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EntityGenerator.Core;
using EntityGenerator.Core.Connector.Abstractions;
using EntityGenerator.Core.Framework.Attributes;
using EntityGenerator.Core.Framework.Utils;
using EntityGenerator.Core.Generator;
using EntityGenerator.Core.Generator.Abstractions;
using EntityGenerator.Core.Metadata;
using EntityGenerator.Core.Models;
using EntityGenerator.Views.Windows;
using Microsoft.Extensions.Options;
using SqlSugar;
using System.ComponentModel;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Wpf.Ui;
using Wpf.Ui.Controls;
using DbType = SqlSugar.DbType;

namespace EntityGenerator.ViewModels;

/// <summary>
/// 数据库页面视图模型
/// </summary>
[Inject]
public partial class DatabasePageViewModel : ObservableObject
{
    private IMetadataLoader? _metadataLoader;

    [ObservableProperty]
    private SortableObservableCollection<SchemaModel> _schemas = default!;

    private readonly SortableObservableCollection<TableModel> _tables = default!;

    [ObservableProperty]
    private string _filterText = string.Empty;

    public DatabasePageViewModel()
    {
        Schemas = new SortableObservableCollection<SchemaModel>([], SchemaSortComparer.Ascending);
        _tables = new FilteableSortableObservableCollection<TableModel>([], TableSortComparer.Ascending);

        TablesView = CollectionViewSource.GetDefaultView(_tables);
        TablesView.Filter = o => ((TableModel)o).Metadata.TableName.StartsWith(FilterText, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 连接对象
    /// </summary>
    public IConnection Connection { get; set; } = default!;

    /// <summary>
    /// 表的视图（用于过滤，过滤不会影响数据源，只会对数据视图进行操作）
    /// </summary>
    public ICollectionView TablesView { get; }

    /// <summary>
    /// 表的集合
    /// </summary>
    public ICollection<TableModel> Tables => _tables;

    private bool _canGenerate = false;
    public bool CanGenerate
    {
        get => _canGenerate;
        set
        {
            _canGenerate = value;
            OnPropertyChanged(nameof(CanGenerate));
        }
    }

    public event EventHandler<EventArgs>? SchemaLoaded;

    /// <summary>
    /// 切换连接时清除集合数据（因为查询元数据开启了缓存，这里就没必要缓存了，释放数据绑定的内存压力）
    /// </summary>
    public void Clear()
    {
        Schemas.Clear();
        Tables.Clear();
    }

    /// <summary>
    /// 过滤器文本变更时刷新集合视图
    /// </summary>
    /// <param name="value"></param>
    partial void OnFilterTextChanged(string value)
    {
        TablesView.Refresh();
    }

    /// <summary>
    /// 加载模式
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task LoadSchemasAsync(CancellationToken cancellationToken = default)
    {
        _metadataLoader = GetMetadataLoader();

        if (_metadataLoader is null)
        {
            return;
        }

        try
        {
            AppCore.Loading();

            var schemas = await Task.Run(() => _metadataLoader.LoadSchemasAsync(cancellationToken), cancellationToken);

            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }

            Schemas.Clear();
            Schemas.AddRange(schemas.Select(x => new SchemaModel { Name = x }));

            SchemaLoaded?.Invoke(this, EventArgs.Empty);
        }
        catch
        {
            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }

            throw;
        }
        finally
        {
            AppCore.Loaded();
        }
    }

    /// <summary>
    /// 加载表元数据
    /// </summary>
    /// <param name="model"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task LoadTablesAsync(SchemaModel model, CancellationToken cancellationToken = default)
    {
        _metadataLoader = GetMetadataLoader();

        if (_metadataLoader is null)
        {
            return;
        }

        try
        {
            AppCore.Loading();

            var tables = await Task.Run(() => _metadataLoader.LoadTablesAsync(model.Name, cancellationToken), cancellationToken);

            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }

            _tables.Clear();
            _tables.AddRange(tables.Select(x => new TableModel { IsSelected = false, Metadata = x }));
        }
        catch
        {
            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }

            throw;
        }
        finally
        {
            AppCore.Loaded();
        }
    }

    /// <summary>
    /// 加载列元数据
    /// </summary>
    /// <param name="table"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public async Task LoadColumnMetadata(TableModel table, CancellationToken cancellationToken = default)
    {
        _metadataLoader = GetMetadataLoader();

        if (_metadataLoader is null)
        {
            return;
        }

        try
        {
            var columns = await Task.Run(() => _metadataLoader.LoadColumnsAsync(table.Metadata, cancellationToken), cancellationToken);

            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }

            table.Metadata.Columns = [.. columns];
        }
        catch
        {
            if (cancellationToken.IsCancellationRequested)
            {
                return;
            }

            throw;
        }
    }

    /// <summary>
    /// 生成实体文件
    /// </summary>
    /// <returns></returns>
    public async Task Generate()
    {
        var generateWindow = new GenerateWindow();

        generateWindow.Owner = AppCore.MainWindow;

        var configResult = generateWindow.ShowDialog();

        if (configResult != true)
        {
            return;
        }

        var tables = Tables.Where(x => x.IsSelected).ToList();

        var cts = new CancellationTokenSource();
        var dialogService = AppCore.GetRequiredService<IContentDialogService>();

        var dialog = new ContentDialog
        {
            DialogHost = dialogService.GetDialogHost(),
            Content = "正在生成中",
            Title = "导出实体",
            IsFooterVisible = true,
            CloseButtonText = "取消",
        };

        dialog.Closed += async (s, e) =>
        {
            await cts.CancelAsync();
        };

        await Application.Current.Dispatcher.InvokeAsync(() => dialog.ShowAsync());

        try
        {
            await Task.Run(async () =>
            {
                foreach (var table in tables)
                {
                    if (cts.IsCancellationRequested)
                    {
                        return;
                    }

                    await Task.Run(async () =>
                    {
                        Application.Current.Dispatcher.Invoke(() => dialog.Content = $"正在加载表: {table.Metadata.TableName} 的元数据");

                        await LoadColumnMetadata(table, cts.Token);
                    }, cts.Token);
                }

                Application.Current.Dispatcher.Invoke(() => dialog.Content = "导出中...");

                var generateOptions = AppCore.GetRequiredService<IOptions<GenerateOptions>>().Value;
                var generator = AppCore.GetRequiredKeyedService<IEntityGenerator>(Connection.DbType);

                foreach (var @using in generateOptions.Usings)
                {
                    generator = generator.UsingNamespace(@using);
                }

                await generator
                    .Generate(tables.Select(x => x.Metadata), x =>
                    {
                        foreach (var @interface in generateOptions.Interfaces)
                        {
                            x.Interfaces.Add(@interface);
                        }

                        x.SetNamespace(generateOptions.Namespace);

                        if (!string.IsNullOrWhiteSpace(generateOptions.Suffix))
                        {
                            x.SetEntitySuffix(generateOptions.Suffix);
                        }

                        if (!string.IsNullOrWhiteSpace(generateOptions.BaseClass))
                        {
                            x.SetBaseClass(generateOptions.BaseClass);
                        }

                        x.SetOutputPath(generateOptions.OutputPath);
                    });
            }, cts.Token);

            Application.Current.Dispatcher.Invoke(() =>
            {
                dialog.Content = "导出成功!";
                dialog.CloseButtonText = "关闭";
            });
        }
        catch (TaskCanceledException)
        {

        }
    }

    /// <summary>
    /// 获取 SqlSugar 数据库客户端对象
    /// </summary>
    /// <returns></returns>
    private IMetadataLoader? GetMetadataLoader()
    {
        if (Connection == null)
        {
            return null;
        }

        var connector = AppCore.GetRequiredKeyedService<IConnector>(Connection.DbType);

        return connector?.Connect(Connection);
    }

    /// <summary>
    /// 绑定的命令用于实现全选CheckBox的三种状态控制
    /// </summary>
    /// <param name="checkBox"></param>
    [RelayCommand]
    private void OnSingleChecked(CheckBox checkBox)
    {
        var AtLeastOneSelected = CanGenerate = Tables.Any(x => x.IsSelected);

        checkBox.IsChecked = Tables.All(x => x.IsSelected)
            ? true
            : AtLeastOneSelected
                ? null
                : false;
    }
}