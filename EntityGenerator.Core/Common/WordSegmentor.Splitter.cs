using System.Diagnostics;

namespace EntityGenerator.Core.Common;

public static partial class WordSegmentor
{
    public static WordSplitter Splitter { get; } = new WordSplitter();

    /// <summary>
    /// 无穷格的英文字串单词拆分
    /// </summary>
    public class WordSplitter
    {
        /// <summary>
        /// 单词开支
        /// </summary>
        private readonly Dictionary<string, double> _wordCosts;
        /// <summary>
        /// 最长单词长度
        /// </summary>
        private readonly int _maxWordLength;

        /// <summary>
        /// 构造函数
        /// </summary>
        public WordSplitter()
        {
            // 单词集合
            List<string> words = ["node", "code", "id", "name", "info", "devide", "type", "create", "time", "his", "bg", "color", "op", "page", "num", "add", "btn", "export", "other", "select", "head",
            "style", "body", "sub", "is", "login", "top", "bottom", "left", "ad", "right", "cha", "out", "url", "show", "table", "data", "interface", "request", "method", "group", "role", "old", "new",
            "confirmed", "enterprise", "user", "pwd", "zone", "cent", "alert", "cash", "accept", "term", "bak", "auth", "photo", "father", "level", "mobile", "app", "member", "bind", "transfer", "pinfo",
            "grade", "detail", "ids", "modify", "from", "end", "address", "order", "kd", "next", "sm", "status", "card", "pic", "mofify", "reject", "params", "open", "admin"];
            _wordCosts = words.Select((k, i) => new { Key = k, Value = Math.Log((i + 1) * Math.Log(words.Count)) }).ToDictionary(c => c.Key.ToUpper(), c => c.Value);
            _maxWordLength = words.Select(c => c.Length).Max();
        }

        /// <summary>
        /// 单词拆分
        /// </summary>
        /// <param name="target">没有空格的文本</param>
        /// <returns></returns>
        public string InferSpaces(string target)
        {
            var costs = new List<double>() { 0 };

            foreach (var i in Enumerable.Range(1, target.Length))
            {
                var (c, k) = BestMatch(i);
                costs.Add(c);
            }

            var output = new List<string>();
            var len = target.Length;

            while (len > 0)
            {
                var (c, k) = BestMatch(len);
                // 断言
                Debug.Assert(k > 0);
                Debug.Assert(c == costs[len]);

                // use Substring if your compiler version doesn't support slicing
                // but pay attention that Substring second argument is length, not end index
                output.Add(target[(len - k)..len]);
                len -= k;
            }

            output.Reverse();
            return string.Join(" ", output);

            // 最佳匹配
            (double cost, int length) BestMatch(int i)
            {
                var start = Math.Max(0, i - _maxWordLength);
                // GetRange second argument is length
                var x = costs.GetRange(start, i - start);
                x.Reverse();
                // now, this part is easier to comprehend if it's expanded a bit
                // you can do it in cryptic way too like in python though if you like
                (double cost, int length)? result = null;
                for (var k = 0; k < x.Count; k++)
                {
                    var c = x[k];
                    var sub = target[(i - k - 1)..i];
                    var cost = c + (_wordCosts.TryGetValue(sub, out var value) ? value : 9e99); // 9e99 is just some big number. 9e999 is outside of double range in C#, so use smaller one
                                                                                                // save minimal cost
                    if (result == null || result.Value.cost > cost)
                    {
                        result = (cost, k + 1);
                    }
                }
                // return minimal cost
                return result!.Value;
            }
        }
    }
}