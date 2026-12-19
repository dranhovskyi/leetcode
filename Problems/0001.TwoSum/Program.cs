using LeetCode.TwoSum;

var solution = new Solution();

(int[] nums, int target, string expected)[] cases =
{
    ([2, 7, 11, 15], 9, "[0, 1]"),
    ([3, 2, 4], 6, "[1, 2]"),
    ([3, 3], 6, "[0, 1]"),
};

foreach (var (nums, target, expected) in cases)
{
    var brute = solution.TwoSum1(nums, target);
    var hash = solution.TwoSum2(nums, target);
    Console.WriteLine($"nums=[{string.Join(", ", nums)}], target={target} -> " +
                      $"TwoSum1=[{string.Join(", ", brute)}], TwoSum2=[{string.Join(", ", hash)}] (expected {expected})");
}
