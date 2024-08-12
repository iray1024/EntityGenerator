using EntityGenerator.Core.Framework.Attributes;
using EntityGenerator.Core.Generator.Abstractions;
using SqlSugar;

namespace EntityGenerator.Core.Generator;

[Inject<IEntityGenerator>(ServiceKey = DbType.Oracle)]
internal sealed class OracleGenerator : GeneratorBase, IEntityGenerator
{
    public OracleGenerator()
        : base(typeof(OracleGenerator).Assembly)
    {
    }

    public override string TemplateKey { get; } = "Generator.Template.OracleEntityTemplate";
}