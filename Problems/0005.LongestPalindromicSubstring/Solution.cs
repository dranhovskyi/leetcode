namespace LeetCode.LongestPalindromicSubstring;

// https://leetcode.com/problems/longest-palindromic-substring/
// Brute force: try every length from longest to shortest. Time: O(n^3), Space: O(1)
public class Solution
{
    public string LongestPalindrome(string s)
    {
        for (int length = s.Length; length > 0; length--)
        {
            for (int start = 0; start <= s.Length - length; start++)
            {
                if (Check(s, start, start + length))
                {
                    return s.Substring(start, length);
                }
            }
        }

        return string.Empty;
    }

    private bool Check(string s, int i, int j)
    {
        int left = i;
        int right = j - 1;

        while (left < right)
        {
            if (s[left] != s[right])
                return false;

            left++;
            right--;
        }

        return true;
    }
}
