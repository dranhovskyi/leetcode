using LeetCode.LongestPalindromicSubstring;

var solution = new Solution();

(string s, string expected)[] cases =
{
    ("babad", "bab"),
    ("cbbd", "bb"),
    ("a", "a"),
};

foreach (var (s, expected) in cases)
{
    Console.WriteLine($"s=\"{s}\" -> \"{solution.LongestPalindrome(s)}\" (expected \"{expected}\")");
}
