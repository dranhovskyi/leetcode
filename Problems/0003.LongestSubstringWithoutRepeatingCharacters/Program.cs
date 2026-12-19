using LeetCode.LongestSubstringWithoutRepeatingCharacters;

var solution = new Solution();

(string s, int expected)[] cases =
{
    ("abcabcbb", 3),
    ("bbbbb", 1),
    ("pwwkew", 3),
    ("", 0),
    ("abba", 2),
};

foreach (var (s, expected) in cases)
{
    Console.WriteLine($"s=\"{s}\" -> {solution.LengthOfLongestSubstring(s)} (expected {expected})");
}
