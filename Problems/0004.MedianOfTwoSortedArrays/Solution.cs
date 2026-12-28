namespace LeetCode.MedianOfTwoSortedArrays;

/*
   Let's start with the straightforward approach. If we put the elements of two arrays in one array A and arrange them in order. Assume the merged arrays has a length of n, then the median is:
   - A[n / 2], if n is odd.
   - The average of A[n / 2 - 1] and A[n / 2], if n is even.
   
   However, we do not really need to merge and sort these arrays. Note that both arrays are already sorted, so the smallest element is either the first element of nums1 or the first element of nums2. Therefore, we can set two pointers p1 and p2 at the start of each array, then we can get the smallest element from the nums1 and nums2 by comparing the values nums1[p1] and nums2[p2].
 
   1. Get the total size of two arrays m + n
   
   - If m + n is odd, we are looking for the element at index (m + n) / 2.
   - If m + n is even, we are looking for the average of the elements at indices (m + n) / 2 - 1 and (m + n) / 2.
   
   2. Set two pointers p1 and p2 at the beginning of arrays nums1 and nums2.
   
   3. If both p1 and p2 are in bounds of the arrays, compare the values at p1 and p2:
   
   - If nums1[p1] is smaller than nums2[p2], we move p1 one place to the right.
   - Otherwise, we move p2 one place to the right.
   If p1 is outside nums1, just move p2 one place to the right.
   If p2 is outside nums2, just move p1 one place to the right.
   
   4. Get the target elements and calculate the median:
   
   - If m + n is odd, repeat step 3 by (m + n + 1) / 2 times and return the element from the last step.
   - If m + n is even, repeat step 3 by (m + n) / 2 + 1 times and return the average of the elements from the last two steps.
 */

// https://leetcode.com/problems/median-of-two-sorted-arrays/
public class Solution {
    /*
    Dirty solution, not fit O(log(n+m)) complexity, it is 0(m+n) because of arrays concat operation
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
    */ 
    
    int p1, p2 = 0;

    public double FindMedianSortedArrays(int[] nums1, int[] nums2) 
    {
        int m = nums1.Length;
        int n = nums2.Length; 
        int t = m + n;

        if (t % 2 == 0)
        {
            for (int i = 0; i < t / 2 - 1; ++i)
            {
                int tmp = GetMin(nums1, nums2);
            }

            return (double)(GetMin(nums1, nums2) + GetMin(nums1, nums2)) / 2;
        }
        else
        {
            for (int i = 0; i < t / 2; ++i)
            {
                int tmp = GetMin(nums1, nums2);
            }

            return GetMin(nums1, nums2);
        }
    }

    private int GetMin(int[] nums1, int[] nums2)
    {
        if (p1 < nums1.Length && p2 < nums2.Length)
        {
            if (nums1[p1] < nums2[p2])
            {
                return nums1[p1++];
            }
            else
            {
                return nums2[p2++];
            }
        }
        else if (p1 < nums1.Length)
        {
            return nums1[p1++];
        }
        else if (p2 < nums2.Length)
        {
            return nums2[p2++];
        }

        return -1;
    }
}
