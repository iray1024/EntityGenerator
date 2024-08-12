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

        if (slice.Length == 1)
        {
            slice = WordSegmentor.Splitter.InferSpaces(input).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        }

        var sb = new StringBuilder();

        foreach (var word in slice)
        {
            sb.Append($"{textInfo.ToUpper(word[0])}{textInfo.ToLower(word[1..])}");
        }

        return sb.ToString();
    }
}