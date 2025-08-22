using EntityGenerator.Core.Generator.Abstractions;
using Humanizer;
using RazorLight;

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

        ITemplatePage? template = null;
        var lookupResult = RazorEngine.Handler.Cache.RetrieveTemplate(_entityConfigurationTemplate);
        if (lookupResult.Success)
        {
            template = lookupResult.Template.TemplatePageFactory();
            template.DisableEncoding = true;
        }

        template ??= await RazorEngine.CompileTemplateAsync(_entityConfigurationTemplate);
        var result = await RazorEngine.RenderTemplateAsync(template, generationContext);

        result = result.Replace("<br />", string.Empty);

        await OutputAsync(generationContext, result, $"{generationContext.TableMetadata.TableName.Humanize().Transform(To.LowerCase, To.TitleCase).Replace(" ", string.Empty)}Map");
    }
}