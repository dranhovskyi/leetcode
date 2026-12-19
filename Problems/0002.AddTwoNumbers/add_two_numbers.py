# https://leetcode.com/problems/add-two-numbers/
from typing import List, Optional


# Definition for singly-linked list (as given by LeetCode) + debugging helpers.
class ListNode:
    def __init__(self, val=0, next=None):
        self.val = val
        self.next = next

    @staticmethod
    def from_list(values: List[int]) -> Optional["ListNode"]:
        dummy = curr = ListNode()
        for v in values:
            curr.next = ListNode(v)
            curr = curr.next
        return dummy.next

    def __repr__(self) -> str:
        parts, node = [], self
        while node:
            parts.append(node.val)
            node = node.next
        return str(parts)


# My solution: convert to numbers, add, convert back. Time: O(n+m), Space: O(n+m)
# (Python ints are arbitrary precision, so this is the analog of the C# BigInteger version.)
class Solution1:
    def addTwoNumbers(self, l1: Optional[ListNode], l2: Optional[ListNode]) -> Optional[ListNode]:
        total = self.convertToNumber(l1) + self.convertToNumber(l2)
        return self.convertToListNode(total)

    def convertToListNode(self, number: int) -> ListNode:
        if number == 0:
            return ListNode(0)

        digits = []
        while number > 0:
            digits.append(number % 10)
            number //= 10

        head = None
        for digit in reversed(digits):
            head = ListNode(digit, head)
        return head

    def convertToNumber(self, node: Optional[ListNode]) -> int:
        result, power = 0, 0
        while node is not None:
            result += node.val * 10 ** power
            power += 1
            node = node.next
        return result


# Optimal solution. Time: O(max(n,m)), Space: O(1) extra (O(max(n,m)) for the output)
class Solution2:
    def addTwoNumbers(self, l1: Optional[ListNode], l2: Optional[ListNode]) -> Optional[ListNode]:
        dummyHead = ListNode(0)
        curr = dummyHead
        carry = 0

        while l1 is not None or l2 is not None or carry != 0:
            x = l1.val if l1 is not None else 0
            y = l2.val if l2 is not None else 0
            total = x + y + carry

            carry = total // 10

            curr.next = ListNode(total % 10)
            curr = curr.next

            if l1 is not None:
                l1 = l1.next
            if l2 is not None:
                l2 = l2.next

        return dummyHead.next


if __name__ == "__main__":
    s1, s2 = Solution1(), Solution2()
    cases = [
        ([2, 4, 3], [5, 6, 4], [7, 0, 8]),
        ([0], [0], [0]),
        ([9, 9, 9, 9, 9, 9, 9], [9, 9, 9, 9], [8, 9, 9, 9, 0, 0, 0, 1]),
    ]
    for a, b, expected in cases:
        r1 = s1.addTwoNumbers(ListNode.from_list(a), ListNode.from_list(b))
        r2 = s2.addTwoNumbers(ListNode.from_list(a), ListNode.from_list(b))
        print(f"l1={a}, l2={b} -> Solution1={r1}, Solution2={r2} (expected {expected})")
