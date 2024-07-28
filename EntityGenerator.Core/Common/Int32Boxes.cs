namespace EntityGenerator.Core.Common;

/// <summary>
/// int类型装箱类，编译时装箱避免运行时数据绑定过程中频繁装箱
/// </summary>
internal static class Int32Boxes
{
    internal static readonly object ZeroValueBox = 0;
    internal static readonly object OneValueBox = 1;
    internal static readonly object TwoValueBox = 2;
}