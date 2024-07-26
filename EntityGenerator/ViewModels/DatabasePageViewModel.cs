using CommunityToolkit.Mvvm.ComponentModel;
using EntityGenerator.Core;
using EntityGenerator.Core.Connector.Abstractions;
using EntityGenerator.Core.Framework.Attributes;
using EntityGenerator.Core.Framework.Utils;
using EntityGenerator.Core.Generator.Abstractions;
using EntityGenerator.Core.Generator.Metadata;
using EntityGenerator.Core.Models;
using SqlSugar;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using System.Windows.Threading;

namespace EntityGenerator.ViewModels;

[Inject]
public partial class DatabasePageViewModel : ObservableObject
{
    private ISqlSugarClient? _sqlSugarClient;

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

    public IConnection Connection { get; set; } = default!;

    public ICollectionView TablesView { get; }

    public ICollection<TableModel> Tables => _tables;

    public void Clear()
    {
        Schemas.Clear();
        _tables.Clear();
    }

    partial void OnFilterTextChanged(string value)
    {
        TablesView.Refresh();
    }

    public async Task LoadSchemasAsync()
    {
        _sqlSugarClient = GetDbClient();

        if (_sqlSugarClient is null)
        {
            return;
        }

        try
        {
            AppCore.Loading();

            var schemas = await Task.Run(() => _sqlSugarClient.Ado.SqlQueryAsync<dynamic>("SELECT USERNAME FROM ALL_USERS ORDER BY USERNAME"));

            Schemas.Clear();

            Schemas.AddRange(schemas.Cast<IDictionary<string, object>>()
                .Select(x => new SchemaModel { Name = x["USERNAME"].ToString()! }));
        }
        finally
        {
            AppCore.Loaded();

        }
    }

    public async Task LoadTableMetadata(SchemaModel model)
    {
        _sqlSugarClient = GetDbClient();

        if (_sqlSugarClient is null)
        {
            return;
        }

        try
        {
            AppCore.Loading();

            var tables = await Task.Run(() =>
            {
                return _sqlSugarClient.DbMaintenance.GetTableInfoList((x, y) =>
                {
                    return x is DbType.Oracle
                        ? $"""
                                    SELECT 
                                        at.OWNER, 
                                        at.TABLE_NAME name, 
                                        (select COMMENTS from user_tab_comments where t.table_name=table_name )  as Description
                                        FROM ALL_TABLES at
                                        INNER JOIN user_tables t ON at.TABLE_NAME = t.table_name
                                        WHERE OWNER = '{model.Name}'and at.TABLE_NAME != 'HELP' and at.TABLE_NAME NOT LIKE '%$%'
                                        and at.TABLE_NAME NOT LIKE 'LOGMNRC_%' and at.TABLE_NAME != 'LOGMNRP_CTAS_PART_MAP'
                                        and at.TABLE_NAME != 'LOGMNR_LOGMNR_BUILDLOG' and at.TABLE_NAME != 'SQLPLUS_PRODUCT_PROFILE'
                                        ORDER BY name
                                    """
                        : y;
                })
                .Select(x => new TableModel
                {
                    IsSelected = false,
                    Metadata = new TableMetadata
                    {
                        TableName = x.Name,
                        Description = x.Description
                    }
                });
            });

            _tables.Clear();
            _tables.AddRange(tables);
        }
        finally
        {
            AppCore.Loaded();
        }
    }

    public async Task LoadColumnMetadata(TableModel table)
    {
        _sqlSugarClient = GetDbClient();

        if (_sqlSugarClient is null)
        {
            return;
        }

        await Application.Current.Dispatcher.InvokeAsync(async () =>
        {
            //_sqlSugarClient.Aop.OnError = e =>
            //{

            //};

            //var cols = await _sqlSugarClient.Ado.SqlQueryAsync<object>("""
            //    select      
            //         t1.table_name as TableName,   
            //         t6.comments as TableComment,        
            //         t1.column_id as Id, 
            //         t1.column_name as DbColumnName,     
            //         t5.comments as ColumnComment,       
            //         t1.data_type as DataType,     
            //         t1.data_length as Length,        
            //         t1.data_precision as Precision,  
            //         t1.data_scale as Scale,     
            //         t1.nullable as Nullable
            //    from user_tab_columns t1   
            //    left join user_col_comments t5 on   t1.table_name = t5.table_name and t1.column_name = t5.column_name 
            //    left join user_tab_comments t6 on  t1.table_name = t6.table_name
            //    where t1.table_name='TBOSS_INFO'
            //    order by t1.table_name, t1.column_id
            //    """);

            //foreach (var item in cols.Cast<IDictionary<string, object>>())
            //{
            //    var metadata = new ColumnMetadata()
            //    {
            //        Table = table.Metadata
            //    };

            //    metadata.ColumnName = item["DBCOLUMNNAME"].ToString();
            //    metadata.Description = item["TABLECOMMENT"]?.ToString();
            //    //metadata.DataType = 
            //    //metadata.IsPrimaryKey = 
            //}

            var columns = _sqlSugarClient.DbMaintenance.GetColumnInfosByTableName(table.Metadata.TableName)
                .Select(x => new ColumnModel
                {
                    Metadata = new ColumnMetadata
                    {
                        Table = table.Metadata,
                        ColumnName = x.DbColumnName,
                        Description = x.ColumnDescription,
                        DataType = x.DataType,
                        IsPrimaryKey = x.IsPrimarykey,
                        IsIdentity = x.IsIdentity,
                        IsNullable = x.IsNullable,
                        IsJson = x.IsJson
                    }
                })
                .ToArray();

            table.Metadata.Columns = columns.Select(x => x.Metadata).ToArray();
        });
    }

    public static async Task Generate(IEnumerable<TableModel> tables)
    {
        var generator = AppCore.GetRequiredKeyedService<IEntityGenerator>(DbType.Oracle);

        await generator
            .WithNamespace("System.Linq")
            .Generate(tables.Select(x => x.Metadata), x =>
            {
                x.Interfaces.Add("IEntity");
                x.Interfaces.Add("ILogable");

                x.SetNamespace("PK.SSO.SqlSugar.Entity")
                    .SetBaseClass("EntityBase");

            });
    }

    private ISqlSugarClient? GetDbClient()
    {
        if (Connection == null)
        {
            return null;
        }

        var connector = AppCore.GetRequiredKeyedService<IConnector>(Connection.DbType);

        return connector?.Connect(Connection);
    }
}