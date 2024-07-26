using EntityGenerator.Core.Generator.Metadata;

namespace EntityGenerator.Core.Generator.Abstractions;

public interface IEntityGenerator
{
    Task Generate(IEnumerable<TableMetadata> tableMetadatas, Action<EntityGeneratorConfigurationBuilder> builder);

    IEntityGenerator WithNamespace(string @namespace);
}