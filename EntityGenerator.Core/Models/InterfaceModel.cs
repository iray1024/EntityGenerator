namespace EntityGenerator.Core.Models;

public class InterfaceModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Interface { get; set; } = string.Empty;
}

public class UsingModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Using { get; set; } = string.Empty;
}