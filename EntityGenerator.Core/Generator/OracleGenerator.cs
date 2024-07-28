using EntityGenerator.Core.Framework.Attributes;
using EntityGenerator.Core.Generator.Abstractions;
using EntityGenerator.Core.Generator.Metadata;
using Humanizer;
using SqlSugar;

namespace EntityGenerator.Core.Generator;

[Inject<IEntityGenerator>(ServiceKey = DbType.Oracle)]
internal sealed class OracleGenerator : GeneratorBase, IEntityGenerator
{
    public override void GenerateProperty(ColumnMetadata[] columnMetadatas)
    {
        var idx = 0;
        foreach (var column in columnMetadatas)
        {
            if (!string.IsNullOrWhiteSpace(column.Description))
            {
                Builder.AppendLine("    /// <summary>");
                Builder.AppendLine($"    /// {column.Description}");
                Builder.AppendLine("    /// <summary>");
            }

            var attribute = $"    [SugarColumn(ColumnName = \"{column.ColumnName.ToUpper()}\"";

            if (column.IsPrimaryKey)
            {
                attribute += $", IsPrimaryKey = true";
            }

            if (column.IsIdentity)
            {
                attribute += $", IsIdentity = true";
            }

            if (column.IsJson)
            {
                attribute += $", IsJson = true";
            }

            if (column.IsPrimaryKey)
            {
                attribute += $", OracleSequenceName = \"SEQ_{column.Table.TableName}\"";
            }

            attribute += ")]";

            Builder.AppendLine(attribute);
            Builder.AppendLine($"    public {column.DataType}{(column.IsNullable ? "?" : string.Empty)} {column.ColumnName.Humanize().Transform(To.LowerCase, To.TitleCase).Replace(" ", string.Empty)} {{ get; set; }}");

            if (idx != columnMetadatas.Length - 1)
            {
                Builder.AppendLine();
            }

            idx++;
        }

        /*
         var engine = new RazorLightEngineBuilder()
            .UseEmbeddedResourcesProject(typeof(TableMetadata))
            .EnableDebugMode()
            .UseFileSystemProject(AppContext.BaseDirectory)
            .SetOperatingAssembly(typeof(TableMetadata).Assembly)
            .UseMemoryCachingProvider()
            .DisableEncoding()
            .Build();

        var result = await engine.CompileRenderStringAsync("EntityTemplate", templateContent, model);

        result = result.Replace("<br />", string.Empty);
         */
    }
}