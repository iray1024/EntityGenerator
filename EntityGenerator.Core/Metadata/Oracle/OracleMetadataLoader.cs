using EntityGenerator.Core.Common;
using EntityGenerator.Core.Generator.Metadata;
using Oracle.ManagedDataAccess.Client;
using SqlSugar;
using System.Data;

namespace EntityGenerator.Core.Metadata.Oracle;

/// <summary>
/// <see cref="IMetadataLoader"/> 接口的Oracle实现
/// </summary>
/// <param name="sugarClient"></param>
internal sealed class OracleMetadataLoader(ISqlSugarClient sugarClient) : IMetadataLoader
{
    public ISqlSugarClient SugarClient { get; } = sugarClient;

    public async Task<IEnumerable<string>> LoadSchemasAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var schemas = await Task.Run(() =>
                SugarClient.Ado.SqlQueryAsync<dynamic>(
                    "SELECT USERNAME FROM ALL_USERS ORDER BY USERNAME",
                    new { },
                    cancellationToken),
                cancellationToken);

            return cancellationToken.IsCancellationRequested
                ? ([])
                : schemas.Cast<IDictionary<string, object>>()
                .Select(x => x["USERNAME"].ToString()!);
        }
        catch
        {
            if (cancellationToken.IsCancellationRequested)
            {
                return [];
            }

            throw;
        }
    }

    public async Task<IEnumerable<TableMetadata>> LoadTablesAsync(string schema, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(schema, nameof(schema));

        try
        {
            var tables = SugarClient.DbMaintenance.GetTableInfoList((x, y) =>
                {
                    return $"""
                            SELECT 
                                at.OWNER, 
                                at.TABLE_NAME name, 
                                (select COMMENTS from all_tab_comments where at.table_name=table_name and owner = '{schema}') as Description
                            FROM ALL_TABLES at
                            WHERE at.OWNER = '{schema}' and at.TABLE_NAME != 'HELP' and at.TABLE_NAME NOT LIKE '%$%'
                            and at.TABLE_NAME NOT LIKE 'LOGMNRC_%' and at.TABLE_NAME != 'LOGMNRP_CTAS_PART_MAP'
                            and at.TABLE_NAME != 'LOGMNR_LOGMNR_BUILDLOG' and at.TABLE_NAME != 'SQLPLUS_PRODUCT_PROFILE'
                            ORDER BY name
                            """;
                })
                .Select(x => new TableMetadata
                {
                    TableName = x.Name,
                    Schema = schema,
                    Description = x.Description
                });

            var views = SugarClient.DbMaintenance.GetTableInfoList((x, y) =>
            {
                return $"""
                        SELECT 
                            at.OWNER, 
                            at.VIEW_NAME name, 
                            (select COMMENTS from all_tab_comments where at.view_name=table_name and owner = '{schema}') as Description
                        FROM ALL_VIEWS at
                        WHERE at.OWNER = '{schema}' and at.VIEW_NAME != 'HELP' and at.VIEW_NAME NOT LIKE '%$%'
                        and at.VIEW_NAME NOT LIKE 'LOGMNRC_%' and at.VIEW_NAME != 'LOGMNRP_CTAS_PART_MAP'
                        and at.VIEW_NAME != 'LOGMNR_LOGMNR_BUILDLOG' and at.VIEW_NAME != 'SQLPLUS_PRODUCT_PROFILE'
                        ORDER BY name
                        """;
            })
            .Select(x => new TableMetadata
            {
                TableName = x.Name,
                Schema = schema,
                Description = x.Description
            });

            IEnumerable<string?> sequences;
            if (!SugarClient.DataCache.Servie.ContainsKey<IEnumerable<string?>>(schema))
            {
                sequences = (await SugarClient.Ado
                    .SqlQueryAsync<dynamic>($"SELECT SEQUENCE_NAME FROM all_sequences WHERE SEQUENCE_OWNER = '{schema}'", new { }, cancellationToken))
                    .Cast<IDictionary<string, object>>()
                    .Select(x => x["SEQUENCE_NAME"]!.ToString());

                if (sequences.Any())
                {
                    SugarClient.DataCache.Servie.Add(schema, sequences, 500);
                }
            }

            return cancellationToken.IsCancellationRequested ? ([]) : tables.Concat(views);
        }
        catch
        {
            if (cancellationToken.IsCancellationRequested)
            {
                return [];
            }

            throw;
        }
    }

    public async Task<IEnumerable<ColumnMetadata>> LoadColumnsAsync(TableMetadata metadata, CancellationToken cancellationToken = default)
    {
        var sqlBuilder = ((DbMaintenanceProvider)SugarClient.DbMaintenance).SqlBuilder;

        try
        {
            using var reader = await SugarClient.Ado.GetDataReaderAsync(
            $"select *  /* {Guid.NewGuid()} */ from \"{metadata.Schema}\".{sqlBuilder.GetTranslationTableName(sqlBuilder.GetNoTranslationColumnName(metadata.TableName))} WHERE 1=2");
            var schemaTable = reader.GetSchemaTable();

            if (schemaTable is null)
            {
                return [];
            }

            var columnResult = await SugarClient.Ado.SqlQueryAsync<dynamic>($"""
                select
                     t.column_id as Id, 
                     (select COMMENTS from all_col_comments where t.table_name=table_name and t.column_name=column_name and owner='{metadata.Schema}') as Description,
                     t.column_name as DbColumnName,
                     t.data_type as DataType,     
                     t.data_length as Length,        
                     t.data_precision as Precision,  
                     t.data_scale as Scale,     
                     t.nullable as Nullable
                from all_tab_columns t   
                where t.table_name='{metadata.TableName}' and t.owner='{metadata.Schema}'
                order by t.table_name, t.column_id
                """, new { }, cancellationToken);

            var primaryKeyResult = (await SugarClient.Ado.SqlQueryAsync<dynamic>($"""
                select distinct cu.COLUMN_name KEYNAME  from all_cons_columns cu, all_constraints au 
                where cu.constraint_name = au.constraint_name
                and au.constraint_type = 'P' and au.table_name = '{metadata.TableName}'
                """, new { }, cancellationToken))
                    .Cast<IDictionary<string, object>>();

            IEnumerable<string?>? sequences = null;
            if (SugarClient.DataCache.GetAllKey().Contains(metadata.Schema))
            {
                sequences = SugarClient.DataCache.Get<IEnumerable<string?>>(metadata.Schema);
            }

            var columns = new List<ColumnMetadata>();
            foreach (var item in columnResult.Cast<IDictionary<string, object>>())
            {
                var columnMetadata = new ColumnMetadata()
                {
                    Table = metadata,
                };

                columnMetadata.ColumnName = item["DBCOLUMNNAME"].ToString()!;
                columnMetadata.Description = item["DESCRIPTION"]?.ToString();
                columnMetadata.IsNullable = item["NULLABLE"].ToString() is "Y";

                columns.Add(columnMetadata);
            }

            foreach (DataRow row in schemaTable.Rows)
            {
                var columnName = row["ColumnName"].ToString();

                var dataType = row["DataType"].ToString()!.Replace("System.", "").Trim();
                var isPrimaryKey = primaryKeyResult.Any(x => columnName?.Equals(x["KEYNAME"].ToString(), StringComparison.OrdinalIgnoreCase) == true);

                var columnMetadata = columns.FirstOrDefault(x => x.ColumnName.Equals(columnName, StringComparison.OrdinalIgnoreCase));
                if (columnMetadata is not null)
                {
                    columnMetadata.IsPrimaryKey = isPrimaryKey;
                    columnMetadata.DataType = DataTypeMapper.Map(dataType);

                    if (columnMetadata.IsPrimaryKey && sequences is not null)
                    {
                        var existsSequence = sequences.FirstOrDefault(x => x?.Equals($"SEQ_{metadata.TableName}", StringComparison.OrdinalIgnoreCase) == true);

                        if (existsSequence is not null)
                        {
                            columnMetadata.IsIdentity = true;
                        }
                    }
                }
            }

            return columns;
        }
        catch (TaskCanceledException)
        {
            return [];
        }
        catch (OracleException oe)
        {
            // Oracle驱动中异步取消的异常没有用 “TaskCanceledException” 而是统一封装的 “OracleException” 类型，编号为1013
            if (oe.Number == 1013)
            {
                return [];
            }

            throw;
        }
    }
}