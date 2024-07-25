namespace EntityGenerator.Core.Connector.Oracle;

/// <summary>
/// 标识实例的方式
/// </summary>
internal enum OracleInstanceLocateMode
{
    /// <summary>
    /// 通过SID
    /// </summary>
    Sid = 0,

    /// <summary>
    /// 通过服务名
    /// </summary>
    ServiceName
}