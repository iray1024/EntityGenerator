using EntityGenerator.Core.Connector.Abstractions;
using EntityGenerator.Core.Framework.Utils;
using SqlSugar;
using System.Net;

namespace EntityGenerator.Core.Connector.Oracle;

/// <summary>
/// 连接输入模型
/// </summary>
internal class OracleConnection : IConnection
{
    /// <summary>
    /// 标识符
    /// </summary>
    public string Id { get; set; } = Guid.NewGuid().ToString("D").Replace("-", string.Empty);

    /// <summary>
    /// 排序
    /// </summary>
    public int Sort { get; set; }

    /// <summary>
    /// 数据库类型
    /// </summary>
    public DbType DbType { get; set; }

    /// <summary>
    /// 主机地址
    /// </summary>
    [JsonConverter(typeof(IPAddressJsonConverter))]
    public IPAddress Host { get; set; } = null!;

    /// <summary>
    /// 端口号
    /// </summary>
    public int Port { get; set; }

    /// <summary>
    /// 数据库
    /// </summary>
    public string Database { get; set; } = null!;

    /// <summary>
    /// 标识实例的模式
    /// </summary>
    public OracleInstanceLocateMode Mode { get; set; } = OracleInstanceLocateMode.Sid;

    /// <summary>
    /// 用户名
    /// </summary>
    public string Username { get; set; } = null!;

    /// <summary>
    /// 密码
    /// </summary>
    public string Password { get; set; } = null!;
}