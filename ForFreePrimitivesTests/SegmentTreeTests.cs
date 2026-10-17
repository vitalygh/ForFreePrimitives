using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using ForFreePrimitives;

namespace ForFreePrimitivesTests
{
	[TestClass]
	public class SegmentTreeTests
	{
		[TestMethod]
		public void Tests()
		{
			ProcessDefinedTestCases();
			ProcessRandomTestCases();
		}

		private static Random random = new Random();

		private readonly (int[] target, int[] available, int missingCount)[] maxSegmentTreeTestcases = new[]
		{
			(new int[] { 4,2,5 },
			new int[] { 3,5,4 },
			1),
			(new int[] { 3,6,1 },
			new int[] { 6,4,7 },
			0),
			(new int[] { 215, 99, 907, 682, 222, 301, 253, 834, 452, 163, 712, 272, 568, 338, 392, 296, 671, 373, 531, 822, 111, 848, 756, 589, 795, 851, 164, 360, 860, 779, 735, 162, 219, 801, 246, 112, 611 },
			new int[] { 287, 33, 183, 641, 669, 841, 813, 580, 165, 46, 574, 823, 171, 662, 831, 333, 142, 351, 313, 334, 575, 412, 353, 264, 307, 152, 763, 425, 469, 544, 980, 564, 911, 926, 231, 246, 247 },
			10),
			(new int[] { 560, 84, 525, 549, 129, 391, 458, 358, 73, 207, 473, 598, 678, 435, 19, 138, 965, 701, 368, 606, 287, 860, 80, 320, 15, 905, 967, 826, 508, 456, 465, 970, 992, 488, 57, 989, 57, 337, 574, 570, 400, 652, 521, 262, 161, 463, 283, 938, 982, 363, 91, 37, 950, 778, 1000, 526, 98 },
			new int[] { 843, 538, 593, 857, 639, 348, 223, 934, 272, 736, 48, 392, 653, 82, 741, 995, 611, 626, 89, 946, 961, 244, 191, 585, 874, 414, 466, 855, 458, 366, 449, 340, 280, 308, 408, 713, 446, 411, 52, 617, 156, 312, 85, 748, 461, 325, 256, 269, 389, 717, 746, 560, 261, 651, 604, 716, 469 },
			12),
			(new int[] { 667, 107, 57, 806, 744, 824, 10, 103, 445, 70, 643, 883, 583, 188, 745, 222, 206, 507, 758, 700, 563, 229, 555, 854, 499, 670, 187, 230, 908, 493, 359, 455, 221, 586, 683, 445, 48 },
			new int[] { 813, 204, 990, 765, 51, 892, 774, 217, 391, 283, 311, 919, 420, 47, 719, 857, 899, 640, 140, 656, 853, 755, 8, 67, 400, 709, 502, 51, 165, 708, 893, 510, 622, 963, 742, 518, 96 },
			6),
		};

		private readonly (int[] nums, int[] queries, (int first, int last)[] result)[] minSegmentTreeTestcases = new (int[] nums, int[] queries, (int first, int last)[] result)[]
		{
			(new int[] { 5,4,3,2,1,2,4,8,3 },
			new int[] { 1,2,3,4,5 },
			new (int first, int last)[] { (-1,-1), (4,4), (3,5), (2,8), (1,8) }),
		};

		private readonly (int[] nums, int[][] queries, int modulo, int[] result)[] sqrSumSegmentTreeTestcases = new (int[] nums, int[][] queries, int modulo, int[] result)[]
		{
			(new int[] {3,3,1,3,3,2,3,2,2,2}, new int[][] {new int[] {0,0,4,3},new int[] {1,8,9},new int[] {0,6,8,1},new int[] {1,1,5},new int[] {0,4,9,2},new int[] {1,4,8},new int[] {0,4,4,3},new int[] {1,8,8},new int[] {0,8,8,2},new int[] {1,4,7},new int[] {0,4,6,1},new int[] {1,4,9},new int[] {0,6,8,2},new int[] {1,9,9},new int[] {0,4,6,2},new int[] {1,9,9},new int[] {0,2,8,3},new int[] {1,8,8},new int[] {0,2,6,1},new int[] {1,2,9}}, 0, new int[] {8,128,166,25,198,308,16,16,144,1094}),
			(new int[] {129651677,41297297,907817122,881011505,356330753,617814220,982228413,779959228,151633800,843755606}, new int[][] {new int[] {0,1,3,203473614},new int[] {1,5,8},new int[] {0,7,8,735183783},new int[] {1,7,8},new int[] {0,4,7,6727069},new int[] {1,6,8},new int[] {0,3,7,221781036},new int[] {1,7,7},new int[] {0,7,7,807403502},new int[] {1,9,9},new int[] {0,6,8,687455261},new int[] {1,1,5},new int[] {0,1,1,197917794},new int[] {1,4,4},new int[] {0,8,9,205682472},new int[] {1,8,8},new int[] {0,5,9,170167937},new int[] {1,0,5},new int[] {0,5,8,854934320},new int[] {1,9,9}}, 1000000007, new int[] {538929147,725381781,731052439,45811105,672962617,693261696,432488755,778973528,363377008,412108478}),
			(new int[] {829204646,893902638,686987227,965502130,671756257,430500885,693319688,750190685,762964419,975235476}, new int[][] {new int[] {0,3,5,535451829},new int[] {1,2,9},new int[] {0,6,7,240230809},new int[] {1,2,5},new int[] {0,2,6,619564919},new int[] {1,8,9},new int[] {0,5,7,322009652},new int[] {1,3,6},new int[] {0,9,9,68538876},new int[] {1,1,7},new int[] {0,0,6,299433782},new int[] {1,2,4},new int[] {0,6,7,706843033},new int[] {1,0,3},new int[] {0,9,9,270510892},new int[] {1,4,8},new int[] {0,9,9,536087100},new int[] {1,4,5},new int[] {0,8,8,722868627},new int[] {1,4,6}}, 1000000007, new int[] {781461427,880060939,576561648,493405484,324531720,967141944,99157584,856275002,598615156,837223574}),
		};

		private readonly int[][] majoritySegmentTreeTestcases = new int[][]
		{
			new int[] { 1, 1, 2, 2, 1, 2, 3, 3, 4, 3, 3, 3, 4  },
			new int[] { 1, 2, 1, 2, 2, 2, 3, 3, 2, 2, 2, 1, 1  },
		};

		private readonly (int[] nums, int[][] segments)[] lengthSegmentTreeTestcases = new[]
		{
			(new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 }, new int[][]
			{
				new int[] { 1, 1, 1, 1 },
				new int[] { 2, 3, 1, 3 },
				new int[] { 1, 3, 1, 3 },
				new int[] { 1, 3, -1, 3 },
				new int[] { 1, 2, -1, 1 },
				new int[] { 3, 3, -1, 0 },
			}),
		};

		private readonly int[][][] segmentTreeTestcases = new[]
		{
			new[]
			{
				new int[] { 10, 20, 1 },
				new int[] { 50, 60, 1 },
				new int[] { 10, 40, 2 },
				new int[] { 5,  15, 3 },
				new int[] { 5,  10, 3 },
				new int[] { 25, 55, 3 },
			},
			new[]
			{
				new int[] { 24, 40, 1 },
				new int[] { 43, 50, 1 },
				new int[] { 27, 43, 2 },
				new int[] { 5,  21, 2 },
				new int[] { 30, 40, 3 },
				new int[] { 14, 29, 3 },
				new int[] { 3,  19, 3 },
				new int[] { 3,  14, 3 },
				new int[] { 25, 39, 4 },
				new int[] { 6,  19, 4 },
			},
		};

		private readonly (int n, (int u, int v)[] edgeSwitches, int[] maxSizes)[] dynamicConnectivityTestCases = new (int n, (int u, int v)[] edges, int[] maxSizes)[]
		{
			(6,
			new(int u, int v)[] { (0,1), (2,3), (4,5), (0,3), (1,4), (0, 5), (0,1), (1,4), (0,5), (0,3) },
			new int[] { 2, 2, 2, 4, 6, 6, 6, 5, 3, 2 }),
		};

		private void ProcessDefinedTestCases()
		{
			foreach (var testcase in segmentTreeTestcases)
				Validate(testcase);
			foreach (var (target, available, missingCount) in maxSegmentTreeTestcases)
				ValidateMax(target, available, missingCount);
			foreach (var (nums, queries, result) in minSegmentTreeTestcases)
				ValidateMin(nums, queries, result);
			foreach (var (nums, segments) in lengthSegmentTreeTestcases)
				ValidateLength(nums, segments);
			foreach (var (nums, queries, modulo, result) in sqrSumSegmentTreeTestcases)
				ValidateSqrSum(nums, queries, modulo, result);
			foreach (var nums in majoritySegmentTreeTestcases)
				ValidateMajority(nums);
			foreach (var (n, edges, maxSizes) in dynamicConnectivityTestCases)
				ValidateDynamicConnectivity(n, edges, maxSizes);
		}

		private void ProcessRandomTestCases()
		{
			var rounds = 5;
			for (var i = 0; i < rounds; i += 1)
			{
				ValidateMinMaxInBounds();
				ValidateMinMaxLazy();
			}
		}

		private void ValidateSqrSum(int[] nums, int[][] queries, int modulo, int[] result)
		{
			var res = new List<int>();
			var tree = new SqrSumSegmentTree(i => nums[i], nums.Length, modulo);
			foreach (var q in queries)
			{
				if (q[0] == 0)
					tree.Update(q[1], q[2], q[3]);
				else if (q[0] == 1)
					res.Add((int)tree.Query(q[1], q[2]));
			}
			if (res.Count != result.Length)
				Assert.Fail($"[{Tools.Dump(nums)}], {res.Count} != {result.Length}");
			for (var i = 0; i < res.Count; i += 1)
				if (res[i] != result[i])
					Assert.Fail($"[{Tools.Dump(nums)}], {i}: {res[i]} != {result[i]}");
		}

		private void ValidateMajority(int[] nums)
		{
			var tree = new MajoritySegmentTree(nums);
			var counter = new Dictionary<int, int>();
			for (var i = 0; i < nums.Length; i += 1)
				for (var j = i; j < nums.Length; j += 1)
				{
					counter.Clear();
					var max = nums[i];
					for (var k = i; k <= j; k += 1)
					{
						var num = nums[k];
						if (counter.TryGetValue(num, out var count))
							counter[num] = count + 1;
						else
							counter.Add(num, 1);
						if ((num != max) && (counter[num] > counter[max]))
							max = num;
					}
					var (v, c) = tree.Query(i, j);
					var length = j - i + 1;
					if (2 * counter[max] > length)
					{
						if (!((v == max) && (c == counter[max])))
							Assert.Fail($"[{Tools.Dump(nums)}] [{i}..{j}] ({v}, {c}) != ({max}, {counter[max]})");
					}
					else if (!(2 * c <= length))
						Assert.Fail($"[{Tools.Dump(nums)}] [{i}..{j}] ({v}, {c}) 2 * {c} > {length}");
				}
		}

		private void ValidateDynamicConnectivity(int n, (int u, int v)[] edgeSwitches, int[] maxSizes)
		{
			var m = new List<int>[n][];
			for (var i = 0; i < m.Length; i += 1)
			{
				m[i] = new List<int>[n];
				for (var j = 0; j < m[i].Length; j += 1)
					m[i][j] = new List<int>();
			}
			for (var i = 0; i < edgeSwitches.Length; i += 1)
			{
				var (u, v) = edgeSwitches[i];
				if (u > v)
					(u, v) = (v, u);
				m[u][v].Add(i);
			}
			var tree = new DynamicConnectivitySegmentTree(edgeSwitches.Length);
			for (var i = 0; i < m.Length; i += 1)
				for (var j = i + 1; j < m[i].Length; j += 1)
				{
					var index = 0;
					var items = m[i][j];
					while (index < items.Count)
					{
						var start = items[index];
						index += 1;
						var end = edgeSwitches.Length;
						if (index < items.Count)
						{
							end = items[index];
							index += 1;
						}
						tree.Update(i, j, start, end - 1);
					}
				}
			var ufu = new UnionFindUndo(n);
			var result = new int[maxSizes.Length];
			tree.Query((u, v) =>
			{
				ufu.Union(u, v, true);
			},
			(u, v) =>
			{
				ufu.Undo();
			},
			(l, r) =>
			{
				if (l == r)
					result[l] = ufu.MaxSize;
			});
			Assert.IsTrue(Enumerable.SequenceEqual(maxSizes, result));
		}

		private void ValidateMinMaxLazy()
		{
			var length = 20;
			var minMaxTest = new int[length];
			var minMaxTestTree = new MinMaxLazySegmentTree(minMaxTest.Length);
			var minVal = -1000;
			var maxVal = 1000;
			var updatesCount = 10;
			for (var i = 0; i < updatesCount; i += 1)
			{
				var start = random.Next(0, minMaxTest.Length);
				var end = random.Next(start, minMaxTest.Length);
				var u = random.Next(minVal, maxVal);
				for (var j = start; j <= end; j += 1)
					minMaxTest[j] += u;
				minMaxTestTree.Update(start, end, u);
			}
			for (var i = 0; i < minMaxTest.Length; i += 1)
				for (var j = i; j < minMaxTest.Length; j += 1)
				{
					var min = minMaxTest[i];
					var max = minMaxTest[i];
					for (var k = i + 1; k <= j; k += 1)
					{
						min = Math.Min(min, minMaxTest[k]);
						max = Math.Max(max, minMaxTest[k]);
					}
					var treeMin = minMaxTestTree.GetMin(i, j);
					var treeMax = minMaxTestTree.GetMax(i, j);
					if (min != treeMin)
						Assert.Fail($"[{Tools.Dump(minMaxTest)}] [{i}..{j}] min {min} != {treeMin}");
					if (max != treeMax)
						Assert.Fail($"[{Tools.Dump(minMaxTest)}] [{i}..{j}] max {max} != {treeMax}");
				}

			var zeroTest = new int[length];
			var prev = 0;
			for (var i = 0; i < zeroTest.Length; i += 1)
			{
				zeroTest[i] = prev + random.Next(-1, 2);
				prev = zeroTest[i];
			}
			var zeroTestTree = new MinMaxLazySegmentTree(zeroTest.Length);
			zeroTestTree.Update(0, zeroTest.Length - 1, zeroTest[0]);
			for (var i = 1; i < zeroTest.Length; i += 1)
			{
				var delta = zeroTest[i] - zeroTest[i - 1];
				if (delta != 0)
					zeroTestTree.Update(i, zeroTest.Length - 1, delta);
			}
			for (var i = 0; i < zeroTest.Length; i += 1)
			{
				var lastZero = -1;
				for (var j = i; j < zeroTest.Length; j += 1)
				{
					if (zeroTest[j] == 0)
						lastZero = j;
					var treeLastZero = zeroTestTree.GetLastZeroIndex(i, j);
					if (lastZero != treeLastZero)
						Assert.Fail($"[{Tools.Dump(zeroTest)}] [{i}..{j}] last zero index {lastZero} != {treeLastZero}");
				}
			}
		}

		private void ValidateMinMaxInBounds()
		{
			var length = 20;
			var minValue = int.MinValue;
			var maxValue = int.MaxValue;
			var testData = new int[length];
			for (var i = 0; i < testData.Length; i += 1)
				testData[i] = random.Next(minValue, maxValue);
			var maxTree = new MaxSegmentTree<int>(testData);
			var minTree = new MinSegmentTree<int>(testData);
			for (var i = 0; i < testData.Length; i += 1)
				for (var j = i; j < testData.Length; j += 1)
				{
					var max = testData[i];
					var min = testData[i];
					var greaterTarget = random.Next(minValue, maxValue);
					var firstGreater = testData[i] > greaterTarget ? i : -1;
					for (var k = i + 1; k <= j; k += 1)
					{
						max = Math.Max(max, testData[k]);
						min = Math.Min(min, testData[k]);
						if ((firstGreater < 0) && (testData[k] > greaterTarget))
							firstGreater = k;
					}
					var lastGreater = -1;
					for (var k = j; k >= i; k -= 1)
					{
						if ((lastGreater < 0) && (testData[k] > greaterTarget))
							lastGreater = k;
					}
					var treeMax = maxTree.GetValueInBounds(i, j);
					var treeMin = minTree.GetValueInBounds(i, j);
					var treeFirstGreater = maxTree.GetFirstGreater(greaterTarget, i, j);
					var treeLastGreater = maxTree.GetLastGreater(greaterTarget, i, j);
					if (max != treeMax)
						Assert.Fail($"[{Tools.Dump(testData)}] [{i},{j}] max {max} != {treeMax}");
					if (min != treeMin)
						Assert.Fail($"[{Tools.Dump(testData)}] [{i},{j}] min {min} != {treeMin}");
					if (firstGreater != treeFirstGreater)
						Assert.Fail($"[{Tools.Dump(testData)}] [{i},{j}] first greater for {greaterTarget} is {firstGreater} != {treeFirstGreater}");
					if (lastGreater != treeLastGreater)
						Assert.Fail($"[{Tools.Dump(testData)}] [{i},{j}] last greater for {greaterTarget} is {lastGreater} != {treeLastGreater}");
				}
		}

		private void ValidateMax(int[] target, int[] available, int missingCount)
		{
			var tree = new MaxSegmentTree<int>(available);
			var missing = 0;
			for (var i = 0; i < target.Length; i += 1)
			{
				var index = tree.GetFirstGreater(target[i] - 1);
				if (index < 0)
					missing += 1;
				else
					tree.Update(index, 0);
			}
			Assert.IsTrue(missing == missingCount, $"{missing} != {missingCount}");
		}

		private void ValidateMin(int[] nums, int[] queries, (int first, int last)[] result)
		{
			var tree = new MinSegmentTree<int>(nums);
			for (var i = 0; i < queries.Length; i += 1)
			{
				var q = queries[i];
				var first = tree.GetFirstLesser(q);
				var last = tree.GetLastLesser(q);
				Assert.IsTrue((first == result[i].first) && (last == result[i].last));
			}
		}

		private void ValidateLength(int[] nums, int[][] segments)
		{
			var tree = new LengthSegmentTree(nums);
			for (var i = 0; i < segments.Length; i += 1)
			{
				var s = segments[i];
				tree.Update(s[0], s[1], s[2]);
				Assert.IsTrue(tree.Length == s[3], $"{i}. {s[3]} != {tree.Length}");
			}
		}

		private void Validate(int[][] testcase)
		{
			var min = int.MaxValue;
			var max = int.MinValue;
			foreach (var segment in testcase)
			{
				min = Math.Min(min, segment[0]);
				max = Math.Max(max, segment[1]);
			}
			var tree = new SegmentTree(min, max);
			var maxCount = 0;
			foreach (var segment in testcase)
			{
				var start = segment[0];
				var end = segment[1];
				var targetMaxCount = segment[2];
				tree.Add(start, end);
				maxCount = Math.Max(maxCount, tree.Query(start, end));
				Assert.IsTrue(maxCount == targetMaxCount);
			}
		}
	}
}

