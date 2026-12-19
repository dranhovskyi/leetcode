namespace LeetCode.ReverseInteger;

// https://leetcode.com/problems/reverse-integer/

public class Solution 
{
    public int Reverse(int x) 
    {
        int output = 0;
        List<int> outputList = new List<int>();
        int multiplier = x < 0 ? -1 : 1;

        if (x < 0) x *= -1;

        while (x != 0)
        {
            int leftover = x % 10;
            outputList.Add(leftover);
            x /= 10;
        }

        for (int j = 0; j < outputList.Count; j++)
        {
            if (output > int.MaxValue / 10 || output < int.MinValue / 10) return 0;

            output = output * 10 + outputList[j];
        }
        
        return output * multiplier;
    }
}