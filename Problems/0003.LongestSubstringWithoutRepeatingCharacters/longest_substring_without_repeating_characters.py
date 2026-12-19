# https://leetcode.com/problems/longest-substring-without-repeating-characters/
# Sliding window + hash map of last seen index. Time: O(n), Space: O(n)
# (See Solution.cs in this folder for the full explanation.)


class Solution:
    def lengthOfLongestSubstring(self, s: str) -> int:
        maxLen = 0
        left = 0
        umap: dict[str, int] = {}

        for right in range(len(s)):
            ch = s[right]

            if ch in umap and umap[ch] >= left:
                left = umap[ch] + 1

            umap[ch] = right

            maxLen = max(maxLen, right - left + 1)

        return maxLen


if __name__ == "__main__":
    solution = Solution()
    cases = [
        ("abcabcbb", 3),
        ("bbbbb", 1),
        ("pwwkew", 3),
        ("", 0),
        ("abba", 2),
    ]
    for s, expected in cases:
        print(f's="{s}" -> {solution.lengthOfLongestSubstring(s)} (expected {expected})')
