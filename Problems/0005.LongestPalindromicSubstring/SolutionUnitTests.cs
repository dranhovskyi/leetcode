using NUnit.Framework;

namespace LeetCode.LongestPalindromicSubstring;

[TestFixture]
public class SolutionUnitTests
{
    [TestCase("babad", new[] { "bab", "aba" })]
    [TestCase("cbbd", new[] { "bb" })]
    [TestCase("a", new[] { "a" })]
    [TestCase("racecar", new[] { "racecar" })]
    public void LongestPalindrome(string s, string[] validAnswers)
    {
        var result = new Solution().LongestPalindrome(s);

        Assert.That(validAnswers, Does.Contain(result));
    }
}
