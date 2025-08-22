namespace EntityGenerator.Core.Generator.Configuration;

public class EntityGeneratorConfigurationBuilder
{
    private readonly EntityGeneratorConfiguration _configuration = new();

    public HashSet<string> Interfaces => _configuration.Interfaces;

    public EntityGeneratorConfigurationBuilder SetNamespace(string @namespace)
    {
        _configuration.Namespace = @namespace;

        return this;
    }

    public EntityGeneratorConfigurationBuilder SetBaseClass(string baseClassName)
    {
        _configuration.BaseClass = baseClassName;

        return this;
    }

    public EntityGeneratorConfigurationBuilder SetEntitySuffix(string entitySuffix)
    {
        _configuration.EntitySuffix = entitySuffix;

        return this;
    }

    public EntityGeneratorConfigurationBuilder SetOutputPath(string outputPath)
    {
        _configuration.OutputPath = outputPath;

        return this;
    }

    public EntityGeneratorConfiguration Build()
    {
        return _configuration;
    }
}