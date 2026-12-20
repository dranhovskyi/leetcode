using NUnit.Framework;

namespace LeetCode.ZigzagConversion;

[TestFixture]
public class SolutionUnitTests
{
    [TestCase("PAYPALISHIRING", 3, "PAHNAPLSIIGYIR")]
    [TestCase("PAYPALISHIRING", 4, "PINALSIGYAHRPI")]
    [TestCase("A", 1, "A")]
    [TestCase("ABCD", 2, "ACBD")]
    public void Test1(string s, int numRows, string expected)
    {
        Solution solution = new Solution();
        
        var result = solution.Convert(s,  numRows);

        Assert.That(result, Is.EqualTo(expected));
    }
}