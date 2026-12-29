using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using ForFreePrimitives;
using System.Linq;

namespace ForFreePrimitivesTests
{
	[TestClass]
	public class StringToolsTests
	{
		[TestMethod]
		public void Tests()
		{
			ProcessDefinedTestCases();
		}

		private readonly (string text, string pattern, int firstIndex)[] kmpTestcases = new []
		{
			("", "", -1),
			("", "", 0),
			("", "a", -1),
			("", "foo", -1),
			("fo", "foo", -1),
			("foo", "foo", 0),
			("oofofoofooo", "f", 2),
			("oofofoofooo", "foo", 4),
			("barfoobarfoo", "foo", 3),
			("foo", "", 0),
			("foo", "o", 1),
			("abcABCabc", "A", 3),
			("jrzm6jjhorimglljrea4w3rlgosts0w2gia17hno2td4qd1jz", "jz", 47),
			("ekkuk5oft4eq0ocpacknhwouic1uua46unx12l37nioq9wbpnocqks6", "ks6", 52),
			("999f2xmimunbuyew5vrkla9cpwhmxan8o98ec", "98ec", 33),
			("9lpt9r98i04k8bz6c6dsrthb96bhi", "96bhi", 24),
			("55u558eqfaod2r2gu42xxsu631xf0zobs5840vl", "5840vl", 33),
			("", "a", -1),
			("x", "a", -1),
			("x", "x", 0),
			("abc", "a", 0),
			("abc", "b", 1),
			("abc", "c", 2),
			("abc", "x", -1),
			("", "ab", -1),
			("bc", "ab", -1),
			("ab", "ab", 0),
			("xab", "ab", 1),
			("", "abc", -1),
			("xbc", "abc", -1),
			("abc", "abc", 0),
			("xabc", "abc", 1),
			("xabxc", "abc", -1),
			("", "abcd", -1),
			("xbcd", "abcd", -1),
			("abcd", "abcd", 0),
			("xabcd", "abcd", 1),
			("xyabcd", "abcd", -1),
			("xbcqq", "abcqq", -1),
			("abcqq", "abcqq", 0),
			("xabcqq", "abcqq", 1),
			("xyabcqq", "abcqq", -1),
			("xabxcqq", "abcqq", -1),
			("xabcqxq", "abcqq", -1),
			("", "01234567", -1),
			("32145678", "01234567", -1),
			("01234567", "01234567", 0),
			("x01234567", "01234567", 1),
			("x0123456x01234567", "01234567", 9),
			("", "0123456789", -1),
			("3214567844", "0123456789", -1),
			("0123456789", "0123456789", 0),
			("x0123456789", "0123456789", 1),
			("x012345678x0123456789", "0123456789", 11),
			("x01234567x89", "0123456789", -1),
			("", "0123456789012345", -1),
			("3214567889012345", "0123456789012345", -1),
			("0123456789012345", "0123456789012345", 0),
			("x0123456789012345", "0123456789012345", 1),
			("x012345678901234x0123456789012345", "0123456789012345", 17),
			("", "01234567890123456789", -1),
			("32145678890123456789", "01234567890123456789", -1),
			("01234567890123456789", "01234567890123456789", 0),
			("x01234567890123456789", "01234567890123456789", 1),
			("x0123456789012345678x01234567890123456789", "01234567890123456789", 21),
			("", "0123456789012345678901234567890", -1),
			("321456788901234567890123456789012345678911", "0123456789012345678901234567890", -1),
			("0123456789012345678901234567890", "0123456789012345678901234567890", 0),
			("x0123456789012345678901234567890", "0123456789012345678901234567890", 1),
			("x012345678901234567890123456789x0123456789012345678901234567890", "0123456789012345678901234567890", 32),
			("", "01234567890123456789012345678901", -1),
			("32145678890123456789012345678901234567890211", "01234567890123456789012345678901", -1),
			("01234567890123456789012345678901", "01234567890123456789012345678901", 0),
			("x01234567890123456789012345678901", "01234567890123456789012345678901", 1),
			("x0123456789012345678901234567890x01234567890123456789012345678901", "01234567890123456789012345678901", 33),
			("xxxxxx012345678901234567890123456789012345678901234567890123456789012", "012345678901234567890123456789012345678901234567890123456789012", 6),
			("", "0123456789012345678901234567890123456789", -1),
			("xx012345678901234567890123456789012345678901234567890123456789012", "0123456789012345678901234567890123456789", 2),
			("xx012345678901234567890123456789012345678901234567890123456789012", "0123456789012345678901234567890123456xxx", -1),
			("xx0123456789012345678901234567890123456789012345678901234567890120123456789012345678901234567890123456xxx", "0123456789012345678901234567890123456xxx", 65),
			("oxoxoxoxoxoxoxoxoxoxoxoy", "oy", 22),
			("oxoxoxoxoxoxoxoxoxoxoxox", "oy", -1),
			("oxoxoxoxoxoxoxoxoxoxox☺", "☺", 22),
			("xx0123456789012345678901234567890123456789012345678901234567890120123456789012345678901234567890123456xxx\xed\x9f\xc0", "\xed\x9f\xc0", 105),
			("ababababbabababbababababbababababbabababa", "abab", 0),
		};

		private static readonly string [] zTestcases = new string[]
		{
			"aaabaab",
			"abcdefgh",
			"aabbaabbcd",
			"ititititvt",
			"abcababacdabcababad",
		};

		private static readonly string[] manacherTestcases = new string[]
		{
			"abcdefgh",
			"abababaa",
			"ababbabbaba",
			"aaaaaaaaaaa",
		};

		private static readonly (string data, int[] result)[] suffixArrayTestcases = new (string data, int[] result)[]
		{
			("ABAACBAB", new int[] { 2,6,0,3,7,1,5,4 }),
			("abcabxabcd", new int[] { 0,6,3,1,7,4,2,8,9,5 }),
		};

		private static readonly (string data, int[] suf, int[] lcp)[] lcpTestcases = new (string data, int[] suf, int[] lcp)[]
		{
			("ABAACBAB", new int[] { 2,6,0,3,7,1,5,4 }, new int[] { 1,2,1,0,1,2,0,-1 }),
			("abcabxabcd", new int[] { 0,6,3,1,7,4,2,8,9,5 }, new int[] { 3,2,0,2,1,0,1,0,0,-1 }),
		};

		private static readonly (string data, int hashLength, int mul, int mod, int[] result)[] rollingHashTestcases = new (string data, int hashLength, int mul, int mod, int[] result)[]
		{
			("a", 1, 10, 1000, new[] { 97 }),
			("abc", 3, 31, 997, new[] { 642 }),
			("abcd", 2, 31, 997, new[] { 114, 146, 178 }),
			("abc", 1, 10, 1000, new[] { 97, 98, 99 }),
			("aaaa", 2, 10, 1000, new[] { 67, 67, 67 }),
			("hello", 2, 31, 1000000007, new[] { 3325, 3239, 3456, 3459 }),
			("abcde", 3, 2, 1000, new[] { 683, 690, 697 }),
			("abcd", 4, 2, 100, new[] { 66 }),
			("hello", 5, 10, 1000000000, new[] { 1152991 }),
			("ab", 5, 10, 1000, new int[] {}),
			("", 1, 10, 1000, new int[] {}),
		};

		private static readonly (string data, int[] indexes)[] leftLesserOrEqualTestcases = new (string data, int[] indexes)[]
		{
			("",          new int[] { }),
			("a",         new[] { -1 }),
			("aa",        new[] { -1, 0 }),
			("ab",        new[] { -1, 0 }),
			("ba",        new[] { -1, -1 }),
			("abc",       new[] { -1, 0, 1 }),
			("cba",       new[] { -1, -1, -1 }),
			("aab",       new[] { -1, 0, 1 }),
			("baa",       new[] { -1, -1, 1 }),
			("abab",      new[] { -1, 0, 0, 2 }),
			("aaaa",      new[] { -1, 0, 1, 2 }),
			("aabbcc",    new[] { -1, 0, 1, 2, 3, 4 }),
			("abcba",     new[] { -1, 0, 1, 1, 0 }),
			("zyxabc",    new[] { -1, -1, -1, -1, 3, 4 }),
			("abcdef",    new[] { -1, 0, 1 }),
		};

		private static readonly (string data, int[] indexes, int start)[] leftLesserOrEqualStartTestcases = new (string data, int[] indexes, int start)[]
		{
			("abcde", new[] { -1, 0, 1, 2, 3 }, 0),
			("abcde", new[] { 0, -1, 1, 2, 3 }, 1),
			("abcde", new[] { 0, 0, -1, 2, 3 }, 2),
			("abcde", new[] { 0, 0, 0, -1, 3 }, 3),
			("abcde", new[] { 0, 0, 0, 0, -1 }, 4),
			("abcde", new[] { -1, 2, 3 }, 2),
			("abcde", new[] { -1, 1, 2, 3 }, 1),
			("aabbcc", new[] { 0, -1, 1, 2, 3, 4 }, 1),
			("aabbcc", new[] { 0, 0, -1, 2, 3, 4 }, 2),
			("aabbcc", new[] { -1, 2, 3 }, 2),
			("aabbcc", new[] { -1, 2, 3, 4 }, 2),
		};

		private static readonly (string data, int[] indexes, int start, int end)[] leftLesserOrEqualStartEndTestcases = new (string data, int[] indexes, int start, int end)[]
		{
			("abcdef", new[] { -1, 0, 1, 0, 0, 0 }, 0, 2),
			("abcdef", new[] { -1, 0, 1, 2, 0, 0 }, 0, 3),
			("abcdef", new[] { -1, 0, 1, 2, 3, 0 }, 0, 4),
			("abcdef", new[] { -1, 0, 1, 2, 3, 4 }, 0, -1),
			("abcdef", new[] { 0, 0, -1, 2, 3, 0 }, 2, 4),
			("abcdef", new[] { 0, 0, -1, 2, 3, 4 }, 2, -1),
			("abcdef", new[] { 0, 0, 0, -1, 0, 0 }, 3, 3),
			("abcdef", new[] { -1, 2, 3 }, 2, 4),
			("abcdef", new[] { -1, 2, 3, 4 }, 2, 5),
			("abcdef", new[] { -1, 2 }, 2, 5),
		};

		private static readonly (string data, int[] indexes)[] leftLesserTestcases = new (string data, int[] indexes)[]
		{
			("",          new int[] { }),
			("a",         new[] { -1 }),
			("aa",        new[] { -1, -1 }),
			("ab",        new[] { -1, 0 }),
			("ba",        new[] { -1, -1 }),
			("abc",       new[] { -1, 0, 1 }),
			("cba",       new[] { -1, -1, -1 }),
			("aab",       new[] { -1, -1, 1 }),
			("baa",       new[] { -1, -1, -1 }),
			("abab",      new[] { -1, 0, -1, 2 }),
			("aaaa",      new[] { -1, -1, -1, -1 }),
			("aabbcc",    new[] { -1, -1, 1, 1, 3, 3 }),
			("abcba",     new[] { -1, 0, 1, 0, -1 }),
			("zyxabc",    new[] { -1, -1, -1, -1, 3, 4 }),
			("abcdef",    new[] { -1, 0, 1 }),
		};

		private static readonly (string data, int[] indexes, int start)[] leftLesserStartTestcases = new (string data, int[] indexes, int start)[]
		{
			("abcde", new[] { -1, 0, 1, 2, 3 }, 0),
			("abcde", new[] { 0, -1, 1, 2, 3 }, 1),
			("abcde", new[] { 0, 0, -1, 2, 3 }, 2),
			("abcde", new[] { 0, 0, 0, -1, 3 }, 3),
			("abcde", new[] { 0, 0, 0, 0, -1 }, 4),
			("abcde", new[] { -1, 2, 3 }, 2),
			("abcde", new[] { -1, 1, 2, 3 }, 1),
			("aabbcc", new[] { 0, -1, 1, 1, 3, 3 }, 1),
			("aabbcc", new[] { 0, 0, -1, -1, 3, 3 }, 2),
			("aabbcc", new[] { -1, -1, 3 }, 2),
			("aabbcc", new[] { -1, -1, 3, 3 }, 2),
		};

		private static readonly (string data, int[] indexes, int start, int end)[] leftLesserStartEndTestcases = new (string data, int[] indexes, int start, int end)[]
		{
			("abcdef", new[] { -1, 0, 1, 0, 0, 0 }, 0, 2),
			("abcdef", new[] { -1, 0, 1, 2, 0, 0 }, 0, 3),
			("abcdef", new[] { -1, 0, 1, 2, 3, 0 }, 0, 4),
			("abcdef", new[] { -1, 0, 1, 2, 3, 4 }, 0, -1),
			("abcdef", new[] { 0, 0, -1, 2, 3, 0 }, 2, 4),
			("abcdef", new[] { 0, 0, -1, 2, 3, 4 }, 2, -1),
			("abcdef", new[] { 0, 0, 0, -1, 0, 0 }, 3, 3),
			("abcdef", new[] { -1, 2, 3 }, 2, 4),
			("abcdef", new[] { -1, 2, 3, 4 }, 2, 5),
			("abcdef", new[] { -1, 2 }, 2, 5),
		};

		private static readonly (string data, int[] indexes)[] leftGreaterOrEqualTestcases = new (string data, int[] indexes)[]
		{
			("",          new int[] { }),
			("a",         new[] { -1 }),
			("aa",        new[] { -1, 0 }),
			("ab",        new[] { -1, -1 }),
			("ba",        new[] { -1, 0 }),
			("abc",       new[] { -1, -1, -1 }),
			("cba",       new[] { -1, 0, 1 }),
			("aab",       new[] { -1, 0, -1 }),
			("baa",       new[] { -1, 0, 1 }),
			("abab",      new[] { -1, -1, 1, 1 }),
			("aaaa",      new[] { -1, 0, 1, 2 }),
			("aabbcc",    new[] { -1, 0, -1, 2, -1, 4 }),
			("abcba",     new[] { -1, -1, -1, 2, 3 }),
			("zyxabc",    new[] { -1, 0, 1, 2, 2, 2 }),
			("edcba",     new[] { -1, 0, 1 }),
		};

		private static readonly (string data, int[] indexes, int start)[] leftGreaterOrEqualStartTestcases = new (string data, int[] indexes, int start)[]
		{
			("edcba", new[] { -1, 0, 1, 2, 3 }, 0),
			("edcba", new[] { 0, -1, 1, 2, 3 }, 1),
			("edcba", new[] { 0, 0, -1, 2, 3 }, 2),
			("edcba", new[] { 0, 0, 0, -1, 3 }, 3),
			("edcba", new[] { 0, 0, 0, 0, -1 }, 4),
			("edcba", new[] { -1, 2, 3 }, 2),
			("edcba", new[] { -1, 1, 2, 3 }, 1),
			("aabbcc", new[] { 0, -1, -1, 2, -1, 4 }, 1),
			("aabbcc", new[] { 0, 0, -1, 2, -1, 4 }, 2),
			("aabbcc", new[] { -1, 2, -1 }, 2),
			("aabbcc", new[] { -1, 2, -1, 4 }, 2),
		};

		private static readonly (string data, int[] indexes, int start, int end)[] leftGreaterOrEqualStartEndTestcases = new (string data, int[] indexes, int start, int end)[]
		{
			("edcba", new[] { -1, 0, 1, 0, 0 }, 0, 2),
			("edcba", new[] { -1, 0, 1, 2, 0 }, 0, 3),
			("edcba", new[] { -1, 0, 1, 2, 3 }, 0, -1),
			("edcba", new[] { 0, 0, -1, 2, 3 }, 2, 4),
			("edcba", new[] { 0, 0, -1, 2, 3 }, 2, -1),
			("edcba", new[] { 0, 0, 0, -1, 0 }, 3, 3),
			("edcba", new[] { -1, 2, 3 }, 2, 4),
			("edcba", new[] { -1, 2, 3 }, 2, -1),
			("edcba", new[] { -1, 2 }, 2, 4),
		};

		private static readonly (string data, int[] indexes)[] leftGreaterTestcases = new (string data, int[] indexes)[]
		{
			("",          new int[] { }),
			("a",         new[] { -1 }),
			("aa",        new[] { -1, -1 }),
			("ab",        new[] { -1, -1 }),
			("ba",        new[] { -1, 0 }),
			("abc",       new[] { -1, -1, -1 }),
			("cba",       new[] { -1, 0, 1 }),
			("aab",       new[] { -1, -1, -1 }),
			("baa",       new[] { -1, 0, 0 }),
			("abab",      new[] { -1, -1, 1, -1 }),
			("aaaa",      new[] { -1, -1, -1, -1 }),
			("aabbcc",    new[] { -1, -1, -1, -1, -1, -1 }),
			("abcba",     new[] { -1, -1, -1, 2, 3 }),
			("zyxabc",    new[] { -1, 0, 1, 2, 2, 2 }),
			("edcba",     new[] { -1, 0, 1 }),
		};

		private static readonly (string data, int[] indexes, int start)[] leftGreaterStartTestcases = new (string data, int[] indexes, int start)[]
		{
			("edcba", new[] { -1, 0, 1, 2, 3 }, 0),
			("edcba", new[] { 0, -1, 1, 2, 3 }, 1),
			("edcba", new[] { 0, 0, -1, 2, 3 }, 2),
			("edcba", new[] { 0, 0, 0, -1, 3 }, 3),
			("edcba", new[] { 0, 0, 0, 0, -1 }, 4),
			("edcba", new[] { -1, 2, 3 }, 2),
			("edcba", new[] { -1, 1, 2, 3 }, 1),
			("aabbcc", new[] { 0, -1, -1, -1, -1, -1 }, 1),
			("aabbcc", new[] { 0, 0, -1, -1, -1, -1 }, 2),
			("aabbcc", new[] { -1, -1, -1 }, 2),
			("aabbcc", new[] { -1, -1, -1, -1 }, 2),
		};

		private static readonly (string data, int[] indexes, int start, int end)[] leftGreaterStartEndTestcases = new (string data, int[] indexes, int start, int end)[]
		{
			("edcba", new[] { -1, 0, 1, 0, 0 }, 0, 2),
			("edcba", new[] { -1, 0, 1, 2, 0 }, 0, 3),
			("edcba", new[] { -1, 0, 1, 2, 3 }, 0, -1),
			("edcba", new[] { 0, 0, -1, 2, 3 }, 2, 4),
			("edcba", new[] { 0, 0, -1, 2, 3 }, 2, -1),
			("edcba", new[] { 0, 0, 0, -1, 0 }, 3, 3),
			("edcba", new[] { -1, 2, 3 }, 2, 4),
			("edcba", new[] { -1, 2, 3 }, 2, -1),
			("edcba", new[] { -1, 2 }, 2, 4),
		};

		private static readonly (string data, int[] indexes)[] rightLesserOrEqualTestcases = new (string data, int[] indexes)[]
		{
			("",          new int[] { }),
			("a",         new[] { 1 }),
			("aa",        new[] { 1, 2 }),
			("ab",        new[] { 2, 2 }),
			("ba",        new[] { 1, 2 }),
			("abc",       new[] { 3, 3, 3 }),
			("cba",       new[] { 1, 2, 3 }),
			("aab",       new[] { 1, 3, 3 }),
			("baa",       new[] { 1, 2, 3 }),
			("abab",      new[] { 2, 2, 4, 4 }),
			("aaaa",      new[] { 1, 2, 3, 4 }),
			("dcba",      new[] { 1, 2, 3, 4 }),
			("aabbcc",    new[] { 1, 6, 3, 6, 5, 6 }),
			("abcba",     new[] { 4, 3, 3, 4, 5 }),
			("zyxabc",    new[] { 1, 2, 3, 6, 6, 6 }),
			("edcba",     new[] { 1, 2, 5 }),
		};

		private static readonly (string data, int[] indexes, int start)[] rightLesserOrEqualStartTestcases = new (string data, int[] indexes, int start)[]
		{
			("edcba", new[] { 1, 2, 3, 4, 5 }, 0),
			("edcba", new[] { 0, 2, 3, 4, 5 }, 1),
			("edcba", new[] { 0, 0, 3, 4, 5 }, 2),
			("edcba", new[] { 0, 0, 0, 4, 5 }, 3),
			("edcba", new[] { 0, 0, 0, 0, 5 }, 4),
			("edcba", new[] { 3, 4, 5 }, 2),
			("edcba", new[] { 2, 3, 4, 5 }, 1),
			("aabbcc", new[] { 0, 6, 3, 6, 5, 6 }, 1),
			("aabbcc", new[] { 0, 0, 3, 6, 5, 6 }, 2),
			("aabbcc", new[] { 3, 6, 6 }, 2),
			("aabbcc", new[] { 3, 6, 5, 6 }, 2),
		};

		private static readonly (string data, int[] indexes, int start, int end)[] rightLesserOrEqualStartEndTestcases = new (string data, int[] indexes, int start, int end)[]
		{
			("edcba", new[] { 1, 2, 5, 0, 0 }, 0, 2),
			("edcba", new[] { 1, 2, 3, 5, 0 }, 0, 3),
			("edcba", new[] { 1, 2, 3, 4, 5 }, 0, -1),
			("edcba", new[] { 0, 0, 3, 4, 5 }, 2, 4),
			("edcba", new[] { 0, 0, 3, 4, 5 }, 2, -1),
			("edcba", new[] { 0, 0, 0, 5, 0 }, 3, 3),
			("edcba", new[] { 3, 5 }, 2, 3),
			("edcba", new[] { 3, 4, 5 }, 2, 4),
			("edcba", new[] { 3, 4, 5 }, 2, -1),
			("edcba", new[] { 3, 5 }, 2, 4),
			("aabbcc", new[] { 3, 6, 5, 6 }, 2, 5),
			("aabbcc", new[] { 3, 6 }, 2, 5),
		};

		private static readonly (string data, int[] indexes)[] rightLesserTestcases = new (string data, int[] indexes)[]
		{
			("",          new int[] { }),
			("a",         new[] { 1 }),
			("aa",        new[] { 2, 2 }),
			("ab",        new[] { 2, 2 }),
			("ba",        new[] { 1, 2 }),
			("abc",       new[] { 3, 3, 3 }),
			("cba",       new[] { 1, 2, 3 }),
			("aab",       new[] { 3, 3, 3 }),
			("baa",       new[] { 1, 3, 3 }),
			("abab",      new[] { 4, 2, 4, 4 }),
			("aaaa",      new[] { 4, 4, 4, 4 }),
			("dcba",      new[] { 1, 2, 3, 4 }),
			("aabbcc",    new[] { 6, 6, 6, 6, 6, 6 }),
			("abcba",     new[] { 5, 4, 3, 4, 5 }),
			("zyxabc",    new[] { 1, 2, 3, 6, 6, 6 }),
			("edcba",     new[] { 1, 2, 5 }),
		};

		private static readonly (string data, int[] indexes, int start)[] rightLesserStartTestcases = new (string data, int[] indexes, int start)[]
		{
			("edcba", new[] { 1, 2, 3, 4, 5 }, 0),
			("edcba", new[] { 0, 2, 3, 4, 5 }, 1),
			("edcba", new[] { 0, 0, 3, 4, 5 }, 2),
			("edcba", new[] { 0, 0, 0, 4, 5 }, 3),
			("edcba", new[] { 0, 0, 0, 0, 5 }, 4),
			("edcba", new[] { 3, 4, 5 }, 2),
			("edcba", new[] { 2, 3, 4, 5 }, 1),
			("aabbcc", new[] { 0, 6, 6, 6, 6, 6 }, 1),
			("aabbcc", new[] { 0, 0, 6, 6, 6, 6 }, 2),
			("aabbcc", new[] { 6, 6, 6 }, 2),
			("aabbcc", new[] { 6, 6, 6, 6 }, 2),
		};

		private static readonly (string data, int[] indexes, int start, int end)[] rightLesserStartEndTestcases = new (string data, int[] indexes, int start, int end)[]
		{
			("edcba", new[] { 1, 2, 5, 0, 0 }, 0, 2),
			("edcba", new[] { 1, 2, 3, 5, 0 }, 0, 3),
			("edcba", new[] { 1, 2, 3, 4, 5 }, 0, -1),
			("edcba", new[] { 0, 0, 3, 4, 5 }, 2, 4),
			("edcba", new[] { 0, 0, 3, 4, 5 }, 2, -1),
			("edcba", new[] { 0, 0, 0, 5, 0 }, 3, 3),
			("edcba", new[] { 3, 5 }, 2, 3),
			("edcba", new[] { 3, 4, 5 }, 2, 4),
			("edcba", new[] { 3, 4, 5 }, 2, -1),
			("edcba", new[] { 3, 5 }, 2, 4),
			("aabbcc", new[] { 6, 6, 6, 6 }, 2, 5),
			("aabbcc", new[] { 6, 6 }, 2, 5),
		};

		private static readonly (string data, int[] indexes)[] rightGreaterOrEqualTestcases = new (string data, int[] indexes)[]
		{
			("",          new int[] { }),
			("a",         new[] { 1 }),
			("aa",        new[] { 1, 2 }),
			("ab",        new[] { 1, 2 }),
			("ba",        new[] { 2, 2 }),
			("abc",       new[] { 1, 2, 3 }),
			("cba",       new[] { 3, 3, 3 }),
			("aab",       new[] { 1, 2, 3 }),
			("baa",       new[] { 3, 2, 3 }),
			("abab",      new[] { 1, 3, 3, 4 }),
			("aaaa",      new[] { 1, 2, 3, 4 }),
			("dcba",      new[] { 4, 4, 4, 4 }),
			("aabbcc",    new[] { 1, 2, 3, 4, 5, 6 }),
			("abcba",     new[] { 1, 2, 5, 5, 5 }),
			("zyxabc",    new[] { 6, 6, 6, 4, 5, 6 }),
			("abcde",     new[] { 1, 2, 5 }),
		};

		private static readonly (string data, int[] indexes, int start)[] rightGreaterOrEqualStartTestcases = new (string data, int[] indexes, int start)[]
		{
			("abcde", new[] { 1, 2, 3, 4, 5 }, 0),
			("abcde", new[] { 0, 2, 3, 4, 5 }, 1),
			("abcde", new[] { 0, 0, 3, 4, 5 }, 2),
			("abcde", new[] { 0, 0, 0, 4, 5 }, 3),
			("abcde", new[] { 0, 0, 0, 0, 5 }, 4),
			("abcde", new[] { 3, 4, 5 }, 2),
			("abcde", new[] { 2, 3, 4, 5 }, 1),
			("aabbcc", new[] { 0, 2, 3, 4, 5, 6 }, 1),
			("aabbcc", new[] { 0, 0, 3, 4, 5, 6 }, 2),
			("aabbcc", new[] { 3, 4, 6 }, 2),
			("aabbcc", new[] { 3, 4, 5, 6 }, 2),
			("edcba", new[] { 5, 5, 5 }, 2),
		};

		private static readonly (string data, int[] indexes, int start, int end)[] rightGreaterOrEqualStartEndTestcases = new (string data, int[] indexes, int start, int end)[]
		{
			("abcde", new[] { 1, 2, 5, 0, 0 }, 0, 2),
			("abcde", new[] { 1, 2, 3, 5, 0 }, 0, 3),
			("abcde", new[] { 1, 2, 3, 4, 5 }, 0, -1),
			("abcde", new[] { 0, 0, 3, 4, 5 }, 2, 4),
			("abcde", new[] { 0, 0, 3, 4, 5 }, 2, -1),
			("abcde", new[] { 0, 0, 0, 5, 0 }, 3, 3),
			("abcde", new[] { 3, 5 }, 2, 3),
			("abcde", new[] { 3, 4, 5 }, 2, 4),
			("abcde", new[] { 3, 4, 5 }, 2, -1),
			("abcde", new[] { 3, 5 }, 2, 4),
			("aabbcc", new[] { 3, 4, 5, 6 }, 2, 5),
			("aabbcc", new[] { 3, 6 }, 2, 5),
		};

		private static readonly (string data, int[] indexes)[] rightGreaterTestcases = new (string data, int[] indexes)[]
		{
			("",          new int[] { }),
			("a",         new[] { 1 }),
			("aa",        new[] { 2, 2 }),
			("ab",        new[] { 1, 2 }),
			("ba",        new[] { 2, 2 }),
			("abc",       new[] { 1, 2, 3 }),
			("cba",       new[] { 3, 3, 3 }),
			("aab",       new[] { 2, 2, 3 }),
			("baa",       new[] { 3, 3, 3 }),
			("abab",      new[] { 1, 4, 3, 4 }),
			("aaaa",      new[] { 4, 4, 4, 4 }),
			("dcba",      new[] { 4, 4, 4, 4 }),
			("aabbcc",    new[] { 2, 2, 4, 4, 6, 6 }),
			("abcba",     new[] { 1, 2, 5, 5, 5 }),
			("zyxabc",    new[] { 6, 6, 6, 4, 5, 6 }),
			("abcde",     new[] { 1, 2, 5 }),
		};

		private static readonly (string data, int[] indexes, int start)[] rightGreaterStartTestcases = new (string data, int[] indexes, int start)[]
		{
			("abcde", new[] { 1, 2, 3, 4, 5 }, 0),
			("abcde", new[] { 0, 2, 3, 4, 5 }, 1),
			("abcde", new[] { 0, 0, 3, 4, 5 }, 2),
			("abcde", new[] { 0, 0, 0, 4, 5 }, 3),
			("abcde", new[] { 0, 0, 0, 0, 5 }, 4),
			("abcde", new[] { 3, 4, 5 }, 2),
			("abcde", new[] { 2, 3, 4, 5 }, 1),
			("aabbcc", new[] { 0, 2, 4, 4, 6, 6 }, 1),
			("aabbcc", new[] { 0, 0, 4, 4, 6, 6 }, 2),
			("aabbcc", new[] { 4, 4, 6 }, 2),
			("aabbcc", new[] { 4, 4, 6, 6 }, 2),
			("edcba", new[] { 5, 5, 5 }, 2),
		};

		private static readonly (string data, int[] indexes, int start, int end)[] rightGreaterStartEndTestcases = new (string data, int[] indexes, int start, int end)[]
		{
			("abcde", new[] { 1, 2, 5, 0, 0 }, 0, 2),
			("abcde", new[] { 1, 2, 3, 5, 0 }, 0, 3),
			("abcde", new[] { 1, 2, 3, 4, 5 }, 0, -1),
			("abcde", new[] { 0, 0, 3, 4, 5 }, 2, 4),
			("abcde", new[] { 0, 0, 3, 4, 5 }, 2, -1),
			("abcde", new[] { 0, 0, 0, 5, 0 }, 3, 3),
			("abcde", new[] { 3, 5 }, 2, 3),
			("abcde", new[] { 3, 4, 5 }, 2, 4),
			("abcde", new[] { 3, 4, 5 }, 2, -1),
			("abcde", new[] { 3, 5 }, 2, 4),
			("aabbcc", new[] { 4, 4, 6, 6 }, 2, 5),
			("aabbcc", new[] { 6, 6 }, 2, 5),
		};

		private void ProcessDefinedTestCases()
		{
			foreach ((var text, var pattern, _) in kmpTestcases)
				ValidateKMP(text, pattern);
			foreach (var text in zTestcases)
				ValidateZ(text);
			foreach (var text in manacherTestcases)
				ValidateManacher(text);
			foreach (var (text, arr) in suffixArrayTestcases)
				ValidateSuffixArray(text, arr);
			foreach (var (text, suf, lcp) in lcpTestcases)
				ValidateLCP(text, suf, lcp);
			foreach (var (text, hashLength, mul, mod, result) in rollingHashTestcases)
				ValidateRollingHash(text, hashLength, mul, mod, result);

			foreach (var (text, indexes) in leftLesserOrEqualTestcases)
				ValidateFillNearest((a, b) => StringTools.LeftLesserOrEqual(i => a[i], a.Length, b), text, indexes);
			foreach (var (text, indexes, start) in leftLesserOrEqualStartTestcases)
				ValidateFillNearestStart((a, b, c) => StringTools.LeftLesserOrEqual(i => a[i], a.Length, b, c), text, indexes, start);
			foreach (var (text, indexes, start, end) in leftLesserOrEqualStartEndTestcases)
				ValidateFillNearestStartEnd((a, b, c, d) => StringTools.LeftLesserOrEqual(i => a[i], a.Length, b, c, d), text, indexes, start, end);

			foreach (var (text, indexes) in leftLesserTestcases)
				ValidateFillNearest((a, b) => StringTools.LeftLesser(i => a[i], a.Length, b), text, indexes);
			foreach (var (text, indexes, start) in leftLesserStartTestcases)
				ValidateFillNearestStart((a, b, c) => StringTools.LeftLesser(i => a[i], a.Length, b, c), text, indexes, start);
			foreach (var (text, indexes, start, end) in leftLesserStartEndTestcases)
				ValidateFillNearestStartEnd((a, b, c, d) => StringTools.LeftLesser(i => a[i], a.Length, b, c, d), text, indexes, start, end);

			foreach (var (text, indexes) in leftGreaterOrEqualTestcases)
				ValidateFillNearest((a, b) => StringTools.LeftGreaterOrEqual(i => a[i], a.Length, b), text, indexes);
			foreach (var (text, indexes, start) in leftGreaterOrEqualStartTestcases)
				ValidateFillNearestStart((a, b, c) => StringTools.LeftGreaterOrEqual(i => a[i], a.Length, b, c), text, indexes, start);
			foreach (var (text, indexes, start, end) in leftGreaterOrEqualStartEndTestcases)
				ValidateFillNearestStartEnd((a, b, c, d) => StringTools.LeftGreaterOrEqual(i => a[i], a.Length, b, c, d), text, indexes, start, end);

			foreach (var (text, indexes) in leftGreaterTestcases)
				ValidateFillNearest((a, b) => StringTools.LeftGreater(i => a[i], a.Length, b), text, indexes);
			foreach (var (text, indexes, start) in leftGreaterStartTestcases)
				ValidateFillNearestStart((a, b, c) => StringTools.LeftGreater(i => a[i], a.Length, b, c), text, indexes, start);
			foreach (var (text, indexes, start, end) in leftGreaterStartEndTestcases)
				ValidateFillNearestStartEnd((a, b, c, d) => StringTools.LeftGreater(i => a[i], a.Length, b, c, d), text, indexes, start, end);

			foreach (var (text, indexes) in rightLesserOrEqualTestcases)
				ValidateFillNearest((a, b) => StringTools.RightLesserOrEqual(i => a[i], a.Length, b), text, indexes);
			foreach (var (text, indexes, start) in rightLesserOrEqualStartTestcases)
				ValidateFillNearestStart((a, b, c) => StringTools.RightLesserOrEqual(i => a[i], a.Length, b, c), text, indexes, start);
			foreach (var (text, indexes, start, end) in rightLesserOrEqualStartEndTestcases)
				ValidateFillNearestStartEnd((a, b, c, d) => StringTools.RightLesserOrEqual(i => a[i], a.Length, b, c, d), text, indexes, start, end);

			foreach (var (text, indexes) in rightLesserTestcases)
				ValidateFillNearest((a, b) => StringTools.RightLesser(i => a[i], a.Length, b), text, indexes);
			foreach (var (text, indexes, start) in rightLesserStartTestcases)
				ValidateFillNearestStart((a, b, c) => StringTools.RightLesser(i => a[i], a.Length, b, c), text, indexes, start);
			foreach (var (text, indexes, start, end) in rightLesserStartEndTestcases)
				ValidateFillNearestStartEnd((a, b, c, d) => StringTools.RightLesser(i => a[i], a.Length, b, c, d), text, indexes, start, end);

			foreach (var (text, indexes) in rightGreaterOrEqualTestcases)
				ValidateFillNearest((a, b) => StringTools.RightGreaterOrEqual(i => a[i], a.Length, b), text, indexes);
			foreach (var (text, indexes, start) in rightGreaterOrEqualStartTestcases)
				ValidateFillNearestStart((a, b, c) => StringTools.RightGreaterOrEqual(i => a[i], a.Length, b, c), text, indexes, start);
			foreach (var (text, indexes, start, end) in rightGreaterOrEqualStartEndTestcases)
				ValidateFillNearestStartEnd((a, b, c, d) => StringTools.RightGreaterOrEqual(i => a[i], a.Length, b, c, d), text, indexes, start, end);

			foreach (var (text, indexes) in rightGreaterTestcases)
				ValidateFillNearest((a, b) => StringTools.RightGreater(i => a[i], a.Length, b), text, indexes);
			foreach (var (text, indexes, start) in rightGreaterStartTestcases)
				ValidateFillNearestStart((a, b, c) => StringTools.RightGreater(i => a[i], a.Length, b, c), text, indexes, start);
			foreach (var (text, indexes, start, end) in rightGreaterStartEndTestcases)
				ValidateFillNearestStartEnd((a, b, c, d) => StringTools.RightGreater(i => a[i], a.Length, b, c, d), text, indexes, start, end);
		}

		private List<int> GetValidResult(string text, string pattern)
		{
			var result = new List<int>();
			var start = 0;
			while (start < text.Length)
			{
				var index = text.IndexOf(pattern, start);
				if (index < 0)
					break;
				result.Add(index);
				start = index + 1;
			}
			return result;
		}

		private void ValidateKMP(string text, string pattern)
		{
			var result = StringTools.KMP(text, pattern);
			var validResult = GetValidResult(text, pattern);
			Assert.IsTrue((result != null) && (result.Count == validResult.Count) && Enumerable.SequenceEqual(result, validResult), $"text: {text}, pattern: {pattern}");
		}

		private int CalcZ(string text, int index)
		{
			for (var i = index; i < text.Length; i += 1)
				if (text[i] != text[i - index])
					return i - index;
			return text.Length - index;
		}

		private void ValidateZ(string text)
		{
			var zf = new int[text.Length];
			StringTools.ZFunction(i => text[i], text.Length, zf);
			for (var i = 1; i < text.Length; i += 1)
			{
				var val = CalcZ(text, i);
				if (zf[i] != val)
					Assert.Fail($"\"{text}\" at {i}: {zf[i]} != {val}");
			}
		}

		private int PalindromeOddSize(string text, int index)
		{
			var size = 1;
			for (var i = 1; i < text.Length; i += 1)
			{
				var l = index - i;
				if (l < 0)
					break;
				var r = index + i;
				if (r >= text.Length)
					break;
				if (text[l] != text[r])
					break;
				size += 1;
			}
			return size;
		}

		private int PalindromeEvenSize(string text, int index)
		{
			var size = 0;
			for (var i = 0; i < text.Length; i += 1)
			{
				var l = index - i;
				if (l < 0)
					break;
				var r = index + i + 1;
				if (r >= text.Length)
					break;
				if (text[l] != text[r])
					break;
				size += 1;
			}
			return size;
		}

		private void ValidateManacher(string text)
		{
			var odd = new int[text.Length];
			var even = new int[text.Length];
			StringTools.ManacherOdd(i => text[i], text.Length, odd);
			StringTools.ManacherEven(i => text[i], text.Length, even);
			for (var i = 0; i < text.Length; i += 1)
			{
				var rOdd = PalindromeOddSize(text, i);
				var rEven = PalindromeEvenSize(text, i);
				if (odd[i] != rOdd)
					Assert.Fail($"\"{text}\" odd at {i}: {odd[i]} != {rOdd}");
				if (even[i] != rEven)
					Assert.Fail($"\"{text}\" odd at {i}: {odd[i]} != {rOdd}");
			}
		}

		private void ValidateSuffixArray(string text, int[] arr)
		{
			var suf1 = new int[text.Length];
			StringTools.BuildSuffixArrayLog2N(i => text[i], suf1);
			if (!Enumerable.SequenceEqual(suf1, arr))
				Assert.Fail($"Testcase failed: \"{text}\", new int[] {{ {Tools.Dump(arr)} }}");
			var suf2 = new int[text.Length];
			StringTools.BuildSuffixArray(i => text[i], suf2);
			if (!Enumerable.SequenceEqual(suf2, arr))
				Assert.Fail($"Testcase failed: \"{text}\", new int[] {{ {Tools.Dump(arr)} }}");
		}

		private void ValidateLCP(string text, int[] suf, int[] lcp)
		{
			var result = new int[text.Length];
			StringTools.BuildLCP(i => text[i], suf, result);
			if (!Enumerable.SequenceEqual(lcp, result))
				Assert.Fail($"Testcase failed: \"{text}\", new int[] {{ {Tools.Dump(suf)} }}, new int[] {{ {Tools.Dump(lcp)} }}");
		}

		private void ValidateRollingHash(string text, int hashLength, int mul, int mod, int[] result)
		{
			var size = Math.Max(0, text.Length - hashLength + 1);
			var hash = new int[size];
			foreach (var (i, h) in StringTools.RollingHash(i => text[i], text.Length, hashLength, mul, mod))
				hash[i] = h;
			if (!Enumerable.SequenceEqual(hash, result))
				Assert.Fail($"Testcase failed: \"{text}\", {hashLength}, {mul}, {mod}, new int[] {{ {Tools.Dump(result)} }}");
		}

		private void ValidateFillNearest(Action<string, int[]> func, string text, int[] indexes)
		{
			var result = new int[indexes.Length];
			func(text, result);
			if (!Enumerable.SequenceEqual(indexes, result))
				Assert.Fail($"Testcase failed: \"{text}\", new int[] {{ {Tools.Dump(indexes)} }}");
		}

		private void ValidateFillNearestStart(Action<string, int[], int> func, string text, int[] indexes, int start)
		{
			var result = new int[indexes.Length];
			func(text, result, start);
			if (!Enumerable.SequenceEqual(indexes, result))
				Assert.Fail($"Testcase failed: \"{text}\", new int[] {{ {Tools.Dump(indexes)} }}, {start}");
		}

		private void ValidateFillNearestStartEnd(Action<string, int[], int, int> func, string text, int[] indexes, int start, int end)
		{
			var result = new int[indexes.Length];
			func(text, result, start, end);
			if (!Enumerable.SequenceEqual(indexes, result))
				Assert.Fail($"Testcase failed: \"{text}\", new int[] {{ {Tools.Dump(indexes)} }}, {start}, {end}");
		}
	}
}
