namespace EntityGenerator.Core.Framework.Abstractions;

/// <summary>
/// 导航菜单插件
/// </summary>
public interface INavigationMenuPlugin
{
    public ICollection<object> Connections { get; set; }
}