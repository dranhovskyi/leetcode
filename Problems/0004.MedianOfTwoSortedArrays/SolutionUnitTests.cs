using NUnit.Framework;

namespace LeetCode.MedianOfTwoSortedArrays;

[TestFixture]
public class SolutionUnitTests
{
    private static readonly object[] Cases =
    {
        new object[] { new[] { 1, 3 }, new[] { 2 }, 2.0 },
        new object[] { new[] { 1, 2 }, new[] { 3, 4 }, 2.5 },
        new object[] { new int[] { }, new[] { 1 }, 1.0 },
    };

    [TestCaseSource(nameof(Cases))]
    public void FindMedianSortedArrays(int[] nums1, int[] nums2, double expected)
    {
        var result = new Solution().FindMedianSortedArrays(nums1, nums2);

        Assert.That(result, Is.EqualTo(expected).Within(1e-5));
    }
}
