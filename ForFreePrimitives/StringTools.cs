using System;
using System.Collections.Generic;

namespace ForFreePrimitives
{
	public static class StringTools
	{
        public static List<int> KMP(string text, string pattern)
		{
            return KMP((i) => text[i], text.Length, (i) => pattern[i], pattern.Length);
		}

        public static List<int> KMP<T>(Func<int, T> text, int textLength, Func<int, T> pattern, int patternLength) where T : IComparable
        {
            var indexes = new List<int>();

            if (textLength <= 0)
                return indexes;

            if (patternLength <= 0)
			{
                for (var idx = 0; idx < textLength; idx += 1)
                    indexes.Add(idx);
                return indexes;
			}

            var lps = new int[patternLength];
            LPS(pattern, patternLength, lps);

            var i = 0;
            var j = 0;
            while (i < textLength)
            {
                if (pattern(j).CompareTo(text(i)) == 0)
                {
                    j += 1;
                    i += 1;
                }
                if (j == patternLength)
                {
                    indexes.Add(i - j);
                    j = lps[j - 1];
                }
                else if ((i < textLength) && (pattern(j).CompareTo(text(i))) != 0)
                {
                    if (j != 0)
                        j = lps[j - 1];
                    else
                        i += 1;
                }
            }
            return indexes;
        }

        public static void LPS<T>(Func<int, T> pattern, int patternLength, int[] lps) where T : IComparable
        {
            var length = 0;
            var i = 1;
            lps[0] = 0;

            while (i < patternLength)
            {
                if (pattern(i).CompareTo(pattern(length)) == 0)
                {
                    length += 1;
                    lps[i] = length;
                    i += 1;
                }
                else
                {
                    if (length != 0)
                        length = lps[length - 1];
                    else
                    {
                        lps[i] = length;
                        i += 1;
                    }
                }
            }
        }

        public static void ZFunction<T>(Func<int, T> s, int n, int[] zf) where T : IComparable
        {
            var l = 0;
            var r = 0;
            for (var i = 1; i < n; i += 1)
            {
                if (i <= r)
                    zf[i] = Math.Min(r - i + 1, zf[i - l]);
                while ((i + zf[i] < n) && (s(zf[i]).CompareTo(s(i + zf[i])) == 0))
                    zf[i] += 1;
                if ((i + zf[i] - 1) > r)
                {
                    l = i;
                    r = i + zf[i] - 1;
                }
            }
        }

        public static void BuildSuffixArrayLog2N(Func<int, int> data, int[] suf)
        {
            var n = suf.Length;
            var labels = new int[n];
            for (var i = 0; i < n; i += 1)
                labels[i] = data(i) + 1;
            var hl = 1;
            var grade = new (int a, int b, int i)[n];
            var rounds = (int)Math.Ceiling(Math.Log(n, 2));
            for (var r = 0; r < rounds; r += 1)
            {
                for (var i = 0; i < n; i += 1)
                {
                    var a = labels[i] + 1;
                    var b = (i + hl) < n ? labels[i + hl] + 1 : 0;
                    grade[i] = (a, b, i);
                }
                Array.Sort(grade, (x, y) =>
                {
                    if (x.a == y.a)
                        return x.b.CompareTo(y.b);
                    return x.a.CompareTo(y.a);
                });
                var label = 0;
                labels[grade[0].i] = label;
                for (var i = 1; i < n; i += 1)
                {
                    if ((grade[i - 1].a != grade[i].a) || (grade[i - 1].b != grade[i].b))
                        label += 1;
                    labels[grade[i].i] = label;
                }
                hl *= 2;
            }
            for (var i = 0; i < n; i += 1)
                suf[labels[i]] = i;
        }

        public static void BuildSuffixArray(Func<int, int> data, int[] suf)
        {
            var minVal = data(0);
            var maxVal = data(0);
            for (var i = 1; i < suf.Length; i += 1)
            {
                maxVal = Math.Max(maxVal, data(i));
                minVal = Math.Min(minVal, data(i));
            }
            var range = maxVal - minVal + 1;

            var N = suf.Length + 1;
            var s = new int[N];
            for (var i = 0; i < suf.Length; i += 1)
                s[i] = data(i) - minVal + 1;

            var cnt = new int[range + 1];
            for (var i = 0; i < N; i += 1)
                cnt[s[i]] += 1;

            for (var i = 1; i < cnt.Length; i += 1)
                cnt[i] += cnt[i - 1];

            var p = new int[N];
            for (var i = N - 1; i >= 0; i -= 1)
            {
                cnt[s[i]] -= 1;
                p[cnt[s[i]]] = i;
            }

            var c = new int[N];
            var classes = 1;
            c[p[0]] = 0;

            for (var i = 1; i < N; i += 1)
            {
                if (s[p[i]] != s[p[i - 1]])
                    classes += 1;

                c[p[i]] = classes - 1;
            }

            var pn = new int[N];
            var cn = new int[N];
            var cntClasses = new int[N];

            for (var h = 0; (1 << h) < N; h += 1)
            {
                var len = 1 << h;

                for (var i = 0; i < N; i += 1)
                {
                    pn[i] = p[i] - len;
                    if (pn[i] < 0)
                        pn[i] += N;
                }

                Array.Clear(cntClasses, 0, classes);

                for (var i = 0; i < N; i += 1)
                    cntClasses[c[pn[i]]] += 1;

                for (var i = 1; i < classes; i += 1)
                    cntClasses[i] += cntClasses[i - 1];

                for (var i = N - 1; i >= 0; i -= 1)
                {
                    var cl = c[pn[i]];
                    cntClasses[cl] -= 1;
                    p[cntClasses[cl]] = pn[i];
                }

                cn[p[0]] = 0;
                var newClasses = 1;

                for (var i = 1; i < N; i += 1)
                {
                    var cur = p[i];
                    var prev = p[i - 1];

                    var cur1 = c[cur];
                    var cur2 = c[(cur + len) % N];
                    var prev1 = c[prev];
                    var prev2 = c[(prev + len) % N];

                    if (cur1 != prev1 || cur2 != prev2)
                        newClasses += 1;

                    cn[cur] = newClasses - 1;
                }

                (c, cn) = (cn, c);

                classes = newClasses;

                if (classes == N)
                    break;
            }

            for (var i = 1; i < N; i += 1)
                suf[i - 1] = p[i];
        }

        public static void BuildLCP<T>(Func<int, T> data, int[] suf, int[] lcp) where T : IComparable
        {
            var n = suf.Length;
            var pos = new int[n];
            for (var i = 0; i < n; i += 1)
                pos[suf[i]] = i;
            var k = 0;
            for (var i = 0; i < n; i += 1)
            {
                if (k > 0)
                    k -= 1;
                if (pos[i] == (n - 1))
                {
                    lcp[n - 1] = -1;
                    k = 0;
                    continue;
                }
                var j = suf[pos[i] + 1];
                while ((Math.Max(i + k, j + k) < n) && (data(i + k).CompareTo(data(j + k)) == 0))
                    k += 1;
                lcp[pos[i]] = k;
            }
        }

        public static void ManacherOdd<T>(Func<int, T> s, int n, int[] d) where T : IComparable
        {
            var l = 0;
            var r = 0;
            for (var i = 0; i < n; i += 1)
            {
                if (i < r)
                    d[i] = Math.Min(r - i + 1, d[l + r - i]);
                while ((i - d[i] >= 0) && (i + d[i] < n) && (s(i - d[i]).CompareTo(s(i + d[i])) == 0))
                    d[i] += 1;
                if (i + d[i] - 1 > r)
                {
                    l = i - d[i] + 1;
                    r = i + d[i] - 1;
                }
            }
        }

        public static void ManacherEven<T>(Func<int, T> s, int n, int[] d) where T : IComparable
        {
            var l = 0;
            var r = 0;
            for (var i = 0; i < n - 1; i += 1)
            {
                if (i < r)
                    d[i] = Math.Min(r - i, d[l + r - i - 1]);
                while ((i - d[i] >= 0) && (i + d[i] + 1 < n) && (s(i - d[i]).CompareTo(s(i + d[i] + 1)) == 0))
                    d[i] += 1;
                if (i + d[i] > r)
                {
                    l = i - d[i] + 1;
                    r = i + d[i];
                }
            }
        }

        public static IEnumerable<(int i, int h)> RollingHash(Func<int, int> data, int dataLength, int hashLength, int mul = 101, int mod = 1000000007)
        {
            if (hashLength > dataLength)
                yield break;
            var p = 1L;
            var h = 0L;
            for (var i = 0; i < hashLength; i += 1)
            {
                h *= mul;
                h %= mod;
                h += data(i);
                h %= mod;
                h += mod;
                h %= mod;
                p *= mul;
                p %= mod;
            }
            yield return (0, (int)h);
            for (var i = 0; i < dataLength - hashLength; i += 1)
            {
                h *= mul;
                h %= mod;
                h -= p * data(i) % mod;
                h %= mod;
                h += data(i + hashLength);
                h %= mod;
                h += mod;
                h %= mod;
                yield return (i + 1, (int)h);
            }
        }

        private static void FillNearest(Func<int, int> data, int dataLength, int[] indexes, Func<int, int, bool> condition, bool forward, int start = 0, int end = -1, Stack<int> stack = null)
        {
            var offset = 0;
            if (indexes.Length < dataLength)
                offset = start;
            if (forward)
            {
                if (end < 0)
                    end = Math.Min(start + indexes.Length, dataLength);
                else
                {
                    end = end + 1;
                    end = Math.Min(end, start + indexes.Length);
                    end = Math.Min(end, dataLength);
                }
            }
            var step = 1;
            var defVal = dataLength;
            if (!forward)
            {
                if (indexes.Length < dataLength)
                {
                    offset = start;
                    end = start - 1;
                    start = end + indexes.Length;
                }
                else
                {
                    var beforeStart = start - 1;
                    start = (end >= 0) ? end : dataLength - 1;
                    end = beforeStart;
                }
                step = -1;
                defVal = -1;
            }
            if (stack == null)
                stack = new Stack<int>();
            for (var i = start; i != end; i += step)
            {
                indexes[i - offset] = defVal;
                while ((stack.Count > 0) && condition(data(stack.Peek()), data(i)))
                    indexes[stack.Pop() - offset] = i;
                stack.Push(i);
            }
        }

        public static void LeftLesserOrEqual(Func<int, int> data, int dataLength, int[] indexes, int start = 0, int end = -1, Stack<int> stack = null)
        {
            FillNearest(data, dataLength, indexes, (x, y) => x >= y, false, start, end, stack);
        }

        public static void LeftLesser(Func<int, int> data, int dataLength, int[] indexes, int start = 0, int end = -1, Stack<int> stack = null)
        {
            FillNearest(data, dataLength, indexes, (x, y) => x > y, false, start, end, stack);
        }

        public static void LeftGreaterOrEqual(Func<int, int> data, int dataLength, int[] indexes, int start = 0, int end = -1, Stack<int> stack = null)
        {
            FillNearest(data, dataLength, indexes, (x, y) => x <= y, false, start, end, stack);
        }

        public static void LeftGreater(Func<int, int> data, int dataLength, int[] indexes, int start = 0, int end = -1, Stack<int> stack = null)
        {
            FillNearest(data, dataLength, indexes, (x, y) => x < y, false, start, end, stack);
        }

        public static void RightLesserOrEqual(Func<int, int> data, int dataLength, int[] indexes, int start = 0, int end = -1, Stack<int> stack = null)
        {
            FillNearest(data, dataLength, indexes, (x, y) => x >= y, true, start, end, stack);
        }

        public static void RightLesser(Func<int, int> data, int dataLength, int[] indexes, int start = 0, int end = -1, Stack<int> stack = null)
        {
            FillNearest(data, dataLength, indexes, (x, y) => x > y, true, start, end, stack);
        }

        public static void RightGreaterOrEqual(Func<int, int> data, int dataLength, int[] indexes, int start = 0, int end = -1, Stack<int> stack = null)
        {
            FillNearest(data, dataLength, indexes, (x, y) => x <= y, true, start, end, stack);
        }

        public static void RightGreater(Func<int, int> data, int dataLength, int[] indexes, int start = 0, int end = -1, Stack<int> stack = null)
        {
            FillNearest(data, dataLength, indexes, (x, y) => x < y, true, start, end, stack);
        }
    }
}
