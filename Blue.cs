using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab6
{
    public class Blue
    {
        #region place for your methods (3+)

        public string[] GetWords(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            string[] parts = Regex.Split(text, @"[^\p{L}\d'-]+");
            return parts
                .Select(p => p.Trim('-', '\''))
                .Where(p => p.Length > 0 && p.Any(char.IsLetter) && p.All(c => char.IsLetter(c) || c == '-' || c == '\''))
                .ToArray();
        }

        public string[] GetNumbers(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            MatchCollection m = Regex.Matches(text, @"(?<![\p{L}\d])-?\d+(?:[.,]\d+)?(?![\p{L}\d])");
            string[] res = new string[m.Count];
            for (int i = 0; i < m.Count; i++)
                res[i] = m[i].Value;

            return res;
        }

        public int Parse(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0;

            int i = 0;
            int sign = 1;
            if (text[0] == '-')
            {
                sign = -1;
                i = 1;
            }
            else if (text[0] == '+')
            {
                i = 1;
            }

            int val = 0;
            for (; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '.' || c == ',')
                    break;
                if (c >= '0' && c <= '9')
                    val = val * 10 + (c - '0');
                else
                    break;
            }

            return val * sign;
        }

        private string[] ExtractPlayerWords(char[] arr)
        {
            if (arr == null || arr.Length == 0)
                return Array.Empty<string>();

            string[] res = new string[arr.Length];
            int k = 0;
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < arr.Length; i++)
            {
                if (char.IsLetter(arr[i]))
                {
                    sb.Append(arr[i]);
                }
                else if (sb.Length > 0)
                {
                    res[k++] = sb.ToString();
                    sb.Clear();
                }
            }
            if (sb.Length > 0)
                res[k++] = sb.ToString();

            Array.Resize(ref res, k);
            return res;
        }

        #endregion

        public string[] Task1(string text, int lineSize)
        {
            string[] answer = null;

            // code here
            if (string.IsNullOrWhiteSpace(text) || lineSize <= 0)
                return null;

            string[] w = text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (w.Length == 0 || w.Any(x => x.Length > lineSize))
                return null;

            string[] lines = new string[w.Length];
            int k = 0;
            string cur = w[0];

            for (int i = 1; i < w.Length; i++)
            {
                if (cur.Length + 1 + w[i].Length <= lineSize)
                {
                    cur += " " + w[i];
                }
                else
                {
                    lines[k++] = cur;
                    cur = w[i];
                }
            }
            lines[k++] = cur;

            Array.Resize(ref lines, k);
            answer = lines;
            // end

            return answer;
        }

        public string Task2(string text, string sequence)
        {
            string answer = null;

            // code here
            if (text == null) return null;
            if (string.IsNullOrEmpty(sequence)) return text;

            string[] tokens = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string[] kept = new string[tokens.Length];
            int k = 0;

            for (int i = 0; i < tokens.Length; i++)
            {
                string t = tokens[i];
                string core = Regex.Match(t, @"[\p{L}]+(?:['-][\p{L}]+)*").Value;

                if (core.Length > 0 && core.Contains(sequence))
                {
                    char last = t[t.Length - 1];
                    if (last == '.' || last == '!' || last == '?')
                        kept[k++] = last.ToString();
                }
                else
                {
                    kept[k++] = t;
                }
            }

            answer = string.Join(" ", kept.Take(k)).Trim();
            // end

            return answer;
        }

        public (char, double)[] Task3(string text)
        {
            (char, double)[] answer = null;

            // code here
            string[] w = GetWords(text);
            if (w == null || w.Length == 0)
                return null;

            double total = w.Length;
            answer = w
                .Select(x => char.ToLower(x[0]))
                .GroupBy(c => c)
                .Select(g => (g.Key, g.Count() / total))
                .OrderByDescending(x => x.Item2)
                .ThenBy(x => x.Key)
                .ToArray();
            // end

            return answer;
        }

        public int Task4(string text)
        {
            int answer = 0;

            // code here
            string[] nums = GetNumbers(text);
            if (nums == null || nums.Length == 0)
                return 0;

            for (int i = 0; i < nums.Length; i++)
                answer += Parse(nums[i]);
            // end

            return answer;
        }

        public double Task5(char[][] symbols, out string[][] words)
        {
            double answer = 0;
            words = null;

            // code here
            if (symbols == null || symbols.Length == 0)
                return 0;

            words = new string[symbols.Length][];
            double[] scores = new double[symbols.Length];

            for (int i = 0; i < symbols.Length; i++)
            {
                words[i] = ExtractPlayerWords(symbols[i]);
                scores[i] = words[i].Length;
            }

            Array.Sort(scores);
            int n = scores.Length;
            double median = n % 2 == 1
                ? scores[n / 2]
                : (scores[n / 2 - 1] + scores[n / 2]) / 2.0;

            answer = scores[n - 1] - median;
            // end

            return answer;
        }
    }
}