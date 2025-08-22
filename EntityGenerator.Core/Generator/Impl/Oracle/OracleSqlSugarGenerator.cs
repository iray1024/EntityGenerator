using EntityGenerator.Core.Generator.Abstractions;

namespace EntityGenerator.Core.Generator.Impl.Oracle;

internal sealed class OracleSqlSugarGenerator : GeneratorBase, IEntityGenerator
{
    public OracleSqlSugarGenerator()
        : base(typeof(OracleSqlSugarGenerator).Assembly)
    {
    }

    public override string TemplateKey { get; } = "Generator.Template.OracleEntityTemplate";
}