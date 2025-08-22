using EntityGenerator.Core.Generator.Options;

namespace EntityGenerator.Core.Generator.Abstractions;

/// <summary>
/// 实体生成器工厂
/// </summary>
public interface IEntityGeneratorFactory
{
    IEntityGenerator Create(DatabaseDriverProviderType providerType);
}