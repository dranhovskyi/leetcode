namespace LeetCode.MedianOfTwoSortedArrays;

// https://leetcode.com/problems/median-of-two-sorted-arrays/
public class Solution {
    public double FindMedianSortedArrays(int[] nums1, int[] nums2) {
        double median = 0;
        int[] A = [..nums1, ..nums2];
        Array.Sort(A);
        var n = A.Length;

        if (A.Length % 2 == 0)
        {
            var a = A[n / 2 - 1];
            var b = A[n / 2];
            median = (a + b) / 2.0;
        }
        else
        {
            median = A[n / 2];
        }
        
        return median;
    }
}
