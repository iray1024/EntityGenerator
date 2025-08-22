using Humanizer;
using RazorLight;
using System.IO;
using System.Reflection;

namespace EntityGenerator.Core.Generator.Abstractions;

internal abstract class GeneratorBase : IEntityGenerator
{
    private static readonly string _rootPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "entities");
    protected readonly IRazorLightEngine RazorEngine;
    private static Encoding _encoding;

    static GeneratorBase()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        _encoding = Encoding.GetEncoding("GB2312");
    }

    protected GeneratorBase(Assembly templateResourceAssembly)
    {
        RazorEngine = new RazorLightEngineBuilder()
           .UseEmbeddedResourcesProject(templateResourceAssembly, "EntityGenerator.Core")
           .UseMemoryCachingProvider()
           .DisableEncoding()
           .Build();
    }

    public abstract string TemplateKey { get; }

    public virtual async Task GenerateAsync(GenerationContext generationContext, CancellationToken cancellationToken = default)
    {
        var result = await RenderAsync(generationContext, TemplateKey);
        await OutputAsync(generationContext, result);
    }

    protected async Task<string> RenderAsync(GenerationContext generationContext, string templateKey)
    {
        ITemplatePage? template = null;
        var lookupResult = RazorEngine.Handler.Cache.RetrieveTemplate(templateKey);

        if (lookupResult.Success)
        {
            template = lookupResult.Template.TemplatePageFactory();
            template.DisableEncoding = true;
        }

        template ??= await RazorEngine.CompileTemplateAsync(templateKey);
        var result = await RazorEngine.RenderTemplateAsync(template, generationContext);

        result = result.Replace("<br />", string.Empty);

        return result;
    }

    protected static async Task OutputAsync(GenerationContext generationContext, string templateContent, string? filename = null)
    {
        var outputPath = _rootPath;
        if (!string.IsNullOrWhiteSpace(generationContext.OutputPath))
        {
            outputPath = generationContext.OutputPath;
        }

        if (!Directory.Exists(outputPath))
        {
            Directory.CreateDirectory(outputPath);
        }

        using var fileStream = new FileStream(
            Path.Combine(outputPath, $"{(string.IsNullOrWhiteSpace(filename)
                ? generationContext.TableMetadata.TableName.Humanize().Transform(To.LowerCase, To.TitleCase).Replace(" ", string.Empty) + generationContext.Suffix
                : filename)}.cs"), FileMode.Create, FileAccess.Write);
        using var writer = new StreamWriter(fileStream, Encoding.UTF8);

        await writer.WriteAsync(templateContent.AsMemory(), AppCore.StoppingToken);
    }
}