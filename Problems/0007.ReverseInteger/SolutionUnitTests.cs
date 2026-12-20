using NUnit.Framework;

namespace LeetCode.ReverseInteger;

[TestFixture]
public class SolutionUnitTests
{
    [TestCase(123, 321)]
    [TestCase(-123, -321)]
    [TestCase(120, 21)]
    [TestCase(0, 0)]
    [TestCase(1534236469, 0)] // reversed value overflows int
    public void Reverse(int x, int expected)
    {
        var result = new Solution().Reverse(x);

        Assert.That(result, Is.EqualTo(expected));
    }
}
