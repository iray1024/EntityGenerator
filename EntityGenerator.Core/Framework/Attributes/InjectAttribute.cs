using Microsoft.Extensions.DependencyInjection;

namespace EntityGenerator.Core.Framework.Attributes;

/// <summary>
/// 自动注入泛型特性类
/// </summary>
/// <typeparam name="T"></typeparam>
[AttributeUsage(AttributeTargets.Class)]
public class InjectAttribute<T> : InjectAttribute
    where T : class
{

}

/// <summary>
/// 自动注入特性类
/// </summary>
/// <typeparam name="T"></typeparam>
[AttributeUsage(AttributeTargets.Class)]
public class InjectAttribute : Attribute
{
    public ServiceLifetime ServiceLifetime { get; set; } = ServiceLifetime.Singleton;

    public bool ResolveServiceType { get; set; } = false;

    public object? ServiceKey { get; set; }
}