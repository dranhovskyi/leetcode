# https://leetcode.com/problems/two-sum/
from typing import List


class Solution:
    # Brute force. Time: O(n^2), Space: O(1)
    def twoSum1(self, nums: List[int], target: int) -> List[int]:
        for i in range(len(nums)):
            for j in range(i + 1, len(nums)):
                if nums[i] + nums[j] == target:
                    return [i, j]

        return []

    # Hash map. Time: O(n), Space: O(n)
    def twoSum2(self, nums: List[int], target: int) -> List[int]:
        seen = {}
        for i in range(len(nums)):
            complement = target - nums[i]
            if complement in seen:
                return [seen[complement], i]
            seen[nums[i]] = i

        return []


if __name__ == "__main__":
    solution = Solution()
    cases = [
        ([2, 7, 11, 15], 9, [0, 1]),
        ([3, 2, 4], 6, [1, 2]),
        ([3, 3], 6, [0, 1]),
    ]
    for nums, target, expected in cases:
        print(f"nums={nums}, target={target} -> "
              f"twoSum1={solution.twoSum1(nums, target)}, twoSum2={solution.twoSum2(nums, target)} "
              f"(expected {expected})")
