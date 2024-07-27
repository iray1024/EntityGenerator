using EntityGenerator.Core.Models;
using Microsoft.Extensions.DependencyInjection;
using SqlSugar;
using System.Windows.Media;

namespace EntityGenerator.Core.Connector;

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

    public static IEnumerable<ConnectorModel> GetRegistedDatabaseProvider()
    {
        return _registedDatabaseProvider.Values;
    }
}