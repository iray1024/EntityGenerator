using EntityGenerator.Core.Generator.Metadata;
using SqlSugar;

namespace EntityGenerator.Core.Metadata;

/// <summary>
/// 数据库元数据加载接口
/// </summary>
public interface IMetadataLoader
{
    ISqlSugarClient SugarClient { get; }

    Task<IEnumerable<string>> LoadSchemasAsync(CancellationToken cancellationToken = default);

    Task<IEnumerable<TableMetadata>> LoadTablesAsync(string schema, CancellationToken cancellationToken = default);

    Task<IEnumerable<ColumnMetadata>> LoadColumnsAsync(TableMetadata metadata, CancellationToken cancellationToken = default);
}