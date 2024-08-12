using System.IO;
using System.Windows;

namespace EntityGenerator.Core.Common;

public static partial class WordSegmentor
{
    private static readonly List<char> _alphabet = [.. "abcdefghijklmnopqrstuvwxyz0123456789"];
    private static Dictionary<string, double> _bigrams = [];
    private static Dictionary<string, double> _unigrams = [];
    private static string[] _words = [];

    private const double Total = 1024908267229.0;
    private const int Limit = 24;

    public static async Task LoadAsync()
    {
        var bigramsResourceInfo = Application.GetResourceStream(new Uri("pack://application:,,,/EntityGenerator.Core;component/assets/bigrams.txt"));
        var unigramsResourceInfo = Application.GetResourceStream(new Uri("pack://application:,,,/EntityGenerator.Core;component/assets/unigrams.txt"));
        var wordsResourceInfo = Application.GetResourceStream(new Uri("pack://application:,,,/EntityGenerator.Core;component/assets/words.txt"));

        if (bigramsResourceInfo is null ||
            unigramsResourceInfo is null ||
            wordsResourceInfo is null)
        {
            throw new ResourceReferenceKeyNotFoundException("分词词库资源找不到", "bigrams | unigrams | words");
        }

        _bigrams = (await ReadAllLineAsync(bigramsResourceInfo.Stream)).Select(x => x.Split('\t')).ToDictionary(k => k[0], v => double.Parse(v[1])); ;
        _unigrams = (await ReadAllLineAsync(unigramsResourceInfo.Stream)).Select(x => x.Split('\t')).ToDictionary(k => k[0], v => double.Parse(v[1]));
        _words = await ReadAllLineAsync(wordsResourceInfo.Stream);
    }

    public static string[] Segment(string text)
    {
        try
        {
            return ISegment(text).ToArray();
        }
        catch
        {
            return [];
        }
    }

    private static IEnumerable<string> ISegment(string text)
    {
        var memo = new Dictionary<(string, string), (double, string[])>();

        (double score, string[] words) Search(string text, string previous = "<s>")
        {
            if (string.IsNullOrEmpty(text))
            {
                return (0.0, []);
            }

            IEnumerable<KeyValuePair<double, string[]>> Candidates()
            {
                foreach (var (prefix, suffix) in Divide(text))
                {
                    var prefixScore = Math.Log10(Score(prefix, previous));

                    var pair = (suffix, prefix);

                    if (!memo.TryGetValue(pair, out var value))
                    {
                        value = Search(suffix, prefix);
                        memo[pair] = value;
                    }

                    var (suffixScore, suffixWords) = value;

                    yield return new KeyValuePair<double, string[]>(prefixScore + suffixScore, [prefix, .. suffixWords]);
                }
            }

            var maxTuple = Candidates().MaxBy(x => x.Key);

            return (maxTuple.Key, maxTuple.Value);
        }

        var cleanText = Clean(text);
        var size = 250;
        var prefix = string.Empty;

        for (var offset = 0; offset < cleanText.Length; offset += size)
        {
            var chunk = cleanText.Substring(offset, Math.Min(size, cleanText.Length - offset));

            var (_, chunkWords) = Search(prefix + chunk);
            prefix = string.Join(string.Empty, chunkWords.Skip(Math.Max(0, chunkWords.Length - 5)));

            chunkWords = chunkWords.Length > 5
                ? chunkWords[..^5]
                : ([]);

            foreach (var word in chunkWords)
            {
                yield return word;
            }
        }

        var (_, prefixWords) = Search(prefix);

        foreach (var word in prefixWords)
        {
            yield return word;
        }
    }

    private static IEnumerable<(string prefix, string suffix)> Divide(string text)
    {
        var maxStep = Math.Min(text.Length, Limit);

        for (var pos = 1; pos <= maxStep; pos++)
        {
            yield return (text[..pos], text[pos..]);
        }
    }

    private static double Score(string word, string? previous = null)
    {
        if (previous is null)
        {
            return _unigrams.TryGetValue(word, out var unigram)
                ? unigram / Total
                : 10.0 / (Total * Math.Pow(10, word.Length));
        }

        var bigramPair = $"{previous} {word}";

        return _bigrams.TryGetValue(bigramPair, out var bigram) &&
            _unigrams.ContainsKey(previous)
            ? bigram / Total / Score(previous)
            : Score(word);
    }

    private static string Clean(string text)
    {
        var letters = text.ToLower().Where(_alphabet.Contains);

        return string.Join(string.Empty, letters);
    }

    private static async Task<string[]> ReadAllLineAsync(Stream source)
    {
        using var reader = new StreamReader(source);

        var lines = new List<string>();

        string? line = null;
        while ((line = await reader.ReadLineAsync()) is not null)
        {
            lines.Add(line);
        }

        return lines.ToArray();
    }
}