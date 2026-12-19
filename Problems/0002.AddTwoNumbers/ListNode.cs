namespace LeetCode.AddTwoNumbers;

// Definition for singly-linked list (as given by LeetCode) + debugging helpers.
public class ListNode
{
    public int val;
    public ListNode? next;

    public ListNode(int val = 0, ListNode? next = null)
    {
        this.val = val;
        this.next = next;
    }

    public static ListNode? FromArray(params int[] values)
    {
        ListNode dummy = new ListNode();
        ListNode curr = dummy;
        foreach (var v in values)
        {
            curr.next = new ListNode(v);
            curr = curr.next;
        }
        return dummy.next;
    }

    public override string ToString()
    {
        var parts = new List<int>();
        for (ListNode? n = this; n != null; n = n.next) parts.Add(n.val);
        return "[" + string.Join(", ", parts) + "]";
    }
}
