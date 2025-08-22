using EntityGenerator.Core.Framework.Attributes;
using EntityGenerator.Core.Generator.Abstractions;
using EntityGenerator.Core.Generator.Options;
using SqlSugar;

namespace EntityGenerator.Core.Generator.Impl.Oracle;

[Inject<IEntityGeneratorFactory>(ServiceKey = DbType.Oracle)]
internal sealed class OracleEntityGeneratorFactory : IEntityGeneratorFactory
{
    public IEntityGenerator Create(DatabaseDriverProviderType providerType)
    {
        return providerType switch
        {
            DatabaseDriverProviderType.SqlSugar => new OracleSqlSugarGenerator(),
            DatabaseDriverProviderType.EntityFrameworkCore => new OracleEntityFrameworkCoreGenerator(),
            _ => throw new NotImplementedException(),
        };
    }
}