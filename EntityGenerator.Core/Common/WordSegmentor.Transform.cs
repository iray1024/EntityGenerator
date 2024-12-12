using Humanizer;
using System.Globalization;

namespace EntityGenerator.Core.Common;

public static partial class WordSegmentor
{
    public static ICulturedStringTransformer WordCase { get; } = WordCaseTransformer.Default;
}

internal class WordCaseTransformer : ICulturedStringTransformer
{
    internal static WordCaseTransformer Default = new();

    private WordCaseTransformer() { }

    public string Transform(string input)
    {
        return Transform(input, null);
    }

    public string Transform(string input, CultureInfo? culture)
    {
        culture ??= CultureInfo.CurrentCulture;
        var textInfo = culture.TextInfo;

        var slice = WordSegmentor.Segment(input);
        var slice2 = WordSegmentor.Splitter.InferSpaces(input).Split(' ', StringSplitOptions.RemoveEmptyEntries);

        slice = slice.Length >= slice2.Length ? slice : slice2;

        var sb = new StringBuilder();

        foreach (var word in slice)
        {
            sb.Append($"{textInfo.ToUpper(word[0])}{textInfo.ToLower(word[1..])}");
        }

        return sb.ToString();
    }
}