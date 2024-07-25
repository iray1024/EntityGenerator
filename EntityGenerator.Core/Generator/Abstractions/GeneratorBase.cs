namespace EntityGenerator.Core.Generator.Abstractions;

internal abstract class GeneratorBase : IEntityGenerator
{
    public abstract void GenerateNamespace();

    public abstract void GenerateProperty();

    public virtual void Generate()
    {
        GenerateNamespace();

        GenerateProperty();
    }
}