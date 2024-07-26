using EntityGenerator.Core.Generator.Metadata;

namespace EntityGenerator.Core.Models;

public class TableModel
{
    public bool IsSelected { get; set; } = false;

    public TableMetadata Metadata { get; set; } = null!;
}