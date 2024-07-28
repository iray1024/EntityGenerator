using EntityGenerator.Core.Connector.Abstractions;
using SqlSugar;
using System.Windows.Media;

namespace EntityGenerator.Core.Models;

/// <summary>
/// 数据库连接器模型
/// </summary>
public class ConnectorModel
{
    public string Name { get; set; } = null!;

    public ImageSource? Logo { get; set; }

    public DbType DbType { get; set; }

    public IConnection? Connection { get; set; }
}