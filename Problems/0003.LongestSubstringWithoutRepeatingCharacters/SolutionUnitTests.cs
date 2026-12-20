using NUnit.Framework;

namespace LeetCode.LongestSubstringWithoutRepeatingCharacters;

[TestFixture]
public class SolutionUnitTests
{
    [TestCase("abcabcbb", 3)]
    [TestCase("bbbbb", 1)]
    [TestCase("pwwkew", 3)]
    [TestCase("", 0)]
    [TestCase(" ", 1)]
    [TestCase("abba", 2)]
    public void LengthOfLongestSubstring(string s, int expected)
    {
        var result = new Solution().LengthOfLongestSubstring(s);

        Assert.That(result, Is.EqualTo(expected));
    }
}
