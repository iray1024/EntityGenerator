namespace EntityGenerator.Core.Common;

/// <summary>
/// 布尔类型装箱类，编译时装箱避免运行时数据绑定过程中频繁装箱
/// </summary>
internal static class BooleanBoxes
{
    internal static readonly object TrueBox = true;
    internal static readonly object FalseBox = false;

    internal static object Box(bool value) =>
        value ? TrueBox : FalseBox;

    internal static object? Box(bool? value) =>
        value switch
        {
            true => TrueBox,
            false => FalseBox,
            null => null,
        };
}