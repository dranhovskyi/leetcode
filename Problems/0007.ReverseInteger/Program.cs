using LeetCode.ReverseInteger;

var solution = new Solution();

(int x, int expected)[] cases =
{
    (123, 321),
    (-123, -321),
    (120, 21),
    (0, 0),
    (1534236469, 0), // overflows int when reversed
};

foreach (var (x, expected) in cases)
{
    Console.WriteLine($"x={x} -> {solution.Reverse(x)} (expected {expected})");
}
