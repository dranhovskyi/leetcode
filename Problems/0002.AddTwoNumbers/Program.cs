using LeetCode.AddTwoNumbers;

var solution1 = new Solution1();
var solution2 = new Solution2();

(int[] l1, int[] l2, string expected)[] cases =
{
    ([2, 4, 3], [5, 6, 4], "[7, 0, 8]"),
    ([0], [0], "[0]"),
    ([9, 9, 9, 9, 9, 9, 9], [9, 9, 9, 9], "[8, 9, 9, 9, 0, 0, 0, 1]"),
};

foreach (var (l1, l2, expected) in cases)
{
    var r1 = solution1.AddTwoNumbers(ListNode.FromArray(l1), ListNode.FromArray(l2));
    var r2 = solution2.AddTwoNumbers(ListNode.FromArray(l1), ListNode.FromArray(l2));
    Console.WriteLine($"l1=[{string.Join(", ", l1)}], l2=[{string.Join(", ", l2)}] -> " +
                      $"Solution1={r1}, Solution2={r2} (expected {expected})");
}
