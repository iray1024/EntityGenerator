using EntityGenerator.Core.Generator.Metadata;

namespace EntityGenerator.Core.Generator.Abstractions;

public interface IEntityGenerator
{
    IEntityGenerator UsingNamespace(string @namespace);

    Task Generate(IEnumerable<TableMetadata> tableMetadatas, Action<EntityGeneratorConfigurationBuilder> builder);
}