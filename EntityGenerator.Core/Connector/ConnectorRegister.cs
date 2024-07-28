using EntityGenerator.Core.Models;
using Microsoft.Extensions.DependencyInjection;
using SqlSugar;
using System.Windows.Media;

namespace EntityGenerator.Core.Connector;

/// <summary>
/// 数据库连接器注册类，为了简化注册流程，借助DI来注册数据库提供程序
/// </summary>
public static class ConnectorRegister
{
    private static readonly Dictionary<DbType, ConnectorModel> _registedDatabaseProvider = [];

    public static IServiceCollection Register(this IServiceCollection services, DbType dbType, ImageSource? logo)
    {
        Register(dbType, logo);

        return services;
    }

    private static void Register(DbType dbType, ImageSource? logo)
    {
        var model = new ConnectorModel
        {
            Name = dbType.ToString(),
            DbType = dbType,
            Logo = logo
        };

        _registedDatabaseProvider.Add(dbType, model);
    }

    /// <summary>
    /// 已注册的数据库提供程序，连接配置面板中能显示的数据库列表就从这个方法中获取
    /// </summary>
    /// <returns></returns>
    public static IEnumerable<ConnectorModel> GetRegistedDatabaseProvider()
    {
        return _registedDatabaseProvider.Values;
    }
}