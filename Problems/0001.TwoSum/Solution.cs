namespace LeetCode.TwoSum;

// https://leetcode.com/problems/two-sum/
public class Solution
{
    // Brute force. Time: O(n^2), Space: O(1)
    public int[] TwoSum1(int[] nums, int target)
    {
        for (int i = 0; i < nums.Length; i++)
        {
            for (int j = i + 1; j <= nums.Length - 1; j++)
            {
                var sum = nums[i] + nums[j];

                if (sum == target)
                {
                    return new int[] { i, j };
                }
            }
        }

        // No two sum solution found
        return new int[] { };
    }

    // Hash map. Time: O(n), Space: O(n)
    public int[] TwoSum2(int[] nums, int target)
    {
        Dictionary<int, int> map = new Dictionary<int, int>();
        for (int i = 0; i < nums.Length; i++)
        {
            var complement = target - nums[i];
            if (map.ContainsKey(complement))
            {
                return new int[] { map[complement], i };
            }

            map[nums[i]] = i;
        }

        return new int[] { };
    }
}
