using EntityGenerator.Core.Generator.Abstractions;
using Humanizer;

namespace EntityGenerator.Core.Generator.Impl.Oracle;

internal sealed class OracleEntityFrameworkCoreGenerator : GeneratorBase, IEntityGenerator
{
    private static readonly string _entityConfigurationTemplate = "Generator.Template.EntityFrameworkCoreConfigurationTemplate";

    public OracleEntityFrameworkCoreGenerator()
        : base(typeof(OracleEntityFrameworkCoreGenerator).Assembly)
    {
    }

    public override string TemplateKey { get; } = "Generator.Template.EntityFrameworkCoreEntityTemplate";

    public override async Task GenerateAsync(GenerationContext generationContext, CancellationToken cancellationToken = default)
    {
        await base.GenerateAsync(generationContext, cancellationToken);

        var result = await RenderAsync(generationContext, _entityConfigurationTemplate);
        await OutputAsync(generationContext, result, $"{generationContext.TableMetadata.TableName.Humanize().Transform(To.LowerCase, To.TitleCase).Replace(" ", string.Empty)}Map");
    }
}