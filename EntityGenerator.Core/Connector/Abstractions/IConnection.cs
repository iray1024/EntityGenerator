using SqlSugar;
using System.Net;

namespace EntityGenerator.Core.Connector.Abstractions;

/// <summary>
/// 连接模型
/// </summary>
public interface IConnection
{
    /// <summary>
    /// 标识符
    /// </summary>
    string Id { get; set; }

    /// <summary>
    /// 排序号
    /// </summary>
    int Sort { get; set; }

    /// <summary>
    /// 数据库类型
    /// </summary>
    DbType DbType { get; set; }

    /// <summary>
    /// 主机地址
    /// </summary>
    IPAddress Host { get; set; }

    /// <summary>
    /// 端口号
    /// </summary>
    int Port { get; set; }

    string Database { get; set; }

    /// <summary>
    /// 用户名
    /// </summary>
    string Username { get; set; }

    /// <summary>
    /// 密码
    /// </summary>
    string Password { get; set; }
}