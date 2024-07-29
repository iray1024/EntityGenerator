using EntityGenerator.Core.Generator.Metadata;
using Humanizer;
using System.IO;

namespace EntityGenerator.Core.Generator.Abstractions;

internal abstract class GeneratorBase : IEntityGenerator
{
    private static readonly string _rootPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "entities");
    protected virtual StringBuilder Builder { get; } = new();

    /// <summary>
    /// using的命名空间列表
    /// </summary>
    protected ICollection<string> _namespaces = ["SqlSugar"];
    private EntityGeneratorConfiguration _configuration = default!;

    public virtual void GenerateNamespace()
    {
        // 添加using的命名空间列表
        foreach (var @namespace in _namespaces)
        {
            Builder.AppendLine($"using {@namespace};");
        }

        Builder.AppendLine();

        // 添加实体的命名空间
        Builder.AppendLine($"namespace {_configuration.Namespace};");
        Builder.AppendLine();
    }

    public virtual void GenerateStartClass(TableMetadata tableMetadata)
    {
        if (!string.IsNullOrWhiteSpace(tableMetadata.Description))
        {
            Builder.AppendLine("/// <summary>");
            Builder.AppendLine($"/// {tableMetadata.Description}");
            Builder.AppendLine("/// <summary>");
        }

        Builder.AppendLine($"[SugarTable(\"{tableMetadata.TableName}\")]");
        Builder.Append($"public partial class {tableMetadata.TableName.Humanize().Transform(To.LowerCase, To.TitleCase).Replace(" ", string.Empty)}{_configuration.EntitySuffix}");

        if (!string.IsNullOrWhiteSpace(_configuration.BaseClass))
        {
            Builder.Append($": {_configuration.BaseClass}");
        }

        if (_configuration.Interfaces.Count > 0)
        {
            if (_configuration.BaseClass is null)
            {
                Builder.Append(": ");
            }
            else
            {
                Builder.Append(", ");
            }

            Builder.Append(string.Join(", ", _configuration.Interfaces));
        }

        Builder.AppendLine();
        Builder.AppendLine("{");
    }

    public virtual void GenerateEndClass(TableMetadata tableMetadata)
    {
        Builder.Append('}');
    }

    public abstract void GenerateProperty(ColumnMetadata[] columnMetadatas);

    public virtual async Task Generate(IEnumerable<TableMetadata> tableMetadatas, Action<EntityGeneratorConfigurationBuilder> builder)
    {
        var configurationBuilder = new EntityGeneratorConfigurationBuilder();

        builder(configurationBuilder);

        _configuration = configurationBuilder.Build();

        foreach (var tableMetadata in tableMetadatas)
        {
            GenerateNamespace();

            GenerateStartClass(tableMetadata);

            GenerateProperty(tableMetadata.Columns);

            GenerateEndClass(tableMetadata);

            await Output(Builder, tableMetadata);

            Builder.Clear();
        }
    }

    /// <summary>
    /// 添加需要using的命名空间列表
    /// </summary>
    /// <param name="namespace"></param>
    /// <returns></returns>
    IEntityGenerator IEntityGenerator.UsingNamespace(string @namespace)
    {
        _namespaces.Add(@namespace);

        return this;
    }

    private async Task Output(StringBuilder sb, TableMetadata tableMetadata)
    {
        var outputPath = _rootPath;
        if (!string.IsNullOrWhiteSpace(_configuration.OutputPath))
        {
            outputPath = _configuration.OutputPath;
        }

        if (!Directory.Exists(outputPath))
        {
            Directory.CreateDirectory(outputPath);
        }

        using var fileStream = new FileStream(Path.Combine(outputPath, $"{tableMetadata.TableName}.cs"), FileMode.Create, FileAccess.Write);

        using var writer = new StreamWriter(fileStream);

        await writer.WriteAsync(sb, AppCore.StoppingToken);
    }
}