using NUnit.Framework;

namespace LeetCode.AddTwoNumbers;

[TestFixture]
public class SolutionUnitTests
{
    private static readonly object[] Cases =
    {
        new object[] { new[] { 2, 4, 3 }, new[] { 5, 6, 4 }, new[] { 7, 0, 8 } },
        new object[] { new[] { 0 }, new[] { 0 }, new[] { 0 } },
        new object[] { new[] { 9, 9, 9, 9, 9, 9, 9 }, new[] { 9, 9, 9, 9 }, new[] { 8, 9, 9, 9, 0, 0, 0, 1 } },
    };

    [TestCaseSource(nameof(Cases))]
    public void Solution1_BigInteger(int[] l1, int[] l2, int[] expected)
    {
        var result = new Solution1().AddTwoNumbers(ListNode.FromArray(l1), ListNode.FromArray(l2));

        Assert.That(result?.ToString(), Is.EqualTo(ListNode.FromArray(expected)?.ToString()));
    }

    [TestCaseSource(nameof(Cases))]
    public void Solution2_Optimal(int[] l1, int[] l2, int[] expected)
    {
        var result = new Solution2().AddTwoNumbers(ListNode.FromArray(l1), ListNode.FromArray(l2));

        Assert.That(result?.ToString(), Is.EqualTo(ListNode.FromArray(expected)?.ToString()));
    }
}
