using NUnit.Framework;

namespace LeetCode.TwoSum;

[TestFixture]
public class SolutionUnitTests
{
    private static readonly object[] Cases =
    {
        new object[] { new[] { 2, 7, 11, 15 }, 9, new[] { 0, 1 } },
        new object[] { new[] { 3, 2, 4 }, 6, new[] { 1, 2 } },
        new object[] { new[] { 3, 3 }, 6, new[] { 0, 1 } },
    };

    [TestCaseSource(nameof(Cases))]
    public void TwoSum1_BruteForce(int[] nums, int target, int[] expected)
    {
        var result = new Solution().TwoSum1(nums, target);

        Assert.That(result, Is.EquivalentTo(expected));
    }

    [TestCaseSource(nameof(Cases))]
    public void TwoSum2_HashMap(int[] nums, int target, int[] expected)
    {
        var result = new Solution().TwoSum2(nums, target);

        Assert.That(result, Is.EquivalentTo(expected));
    }
}
