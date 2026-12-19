# https://leetcode.com/problems/longest-palindromic-substring/
# Brute force: try every length from longest to shortest. Time: O(n^3), Space: O(1)


class Solution:
    def longestPalindrome(self, s: str) -> str:
        for length in range(len(s), 0, -1):
            for start in range(len(s) - length + 1):
                if self.check(s, start, start + length):
                    return s[start: start + length]

        return ""

    def check(self, s: str, i: int, j: int) -> bool:
        left: int = i
        right: int = j - 1

        while left < right:
            if s[left] != s[right]:
                return False

            left += 1
            right -= 1

        return True


if __name__ == "__main__":
    solution = Solution()
    cases = [
        ("babad", "bab"),
        ("cbbd", "bb"),
        ("a", "a"),
    ]
    for s, expected in cases:
        print(f's="{s}" -> "{solution.longestPalindrome(s)}" (expected "{expected}")')
