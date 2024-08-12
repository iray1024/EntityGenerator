namespace EntityGenerator.Core.Generator.Abstractions;

public interface IEntityGenerator
{    
    string TemplateKey { get; }

    Task GenerateAsync(GenerationContext generationContext, CancellationToken cancellationToken = default);
}