# https://leetcode.com/problems/reverse-integer/
# Pop digits one by one and push them onto the result, returning 0 if the result
# would leave the signed 32-bit range. Time: O(log10 x), Space: O(log10 x)
#
# Python ints never overflow, so the 32-bit limits are checked explicitly.

INT_MAX = 2**31 - 1
INT_MIN = -(2**31)

class Solution:
    def reverse(self, x: int) -> int:
        output = 0
        digits = []
        multiplier = -1 if x < 0 else 1

        x = abs(x)

        while x != 0:
            digits.append(x % 10)
            x //= 10

        for digit in digits:
            output = output * 10 + digit

        output *= multiplier
        if output < INT_MIN or output > INT_MAX:
            return 0

        return output


if __name__ == "__main__":
    solution = Solution()
    cases = [
        (123, 321),
        (-123, -321),
        (120, 21),
        (0, 0),
        (1534236469, 0),  # overflows 32-bit int when reversed
    ]
    for x, expected in cases:
        print(f"x={x} -> {solution.reverse(x)} (expected {expected})")
