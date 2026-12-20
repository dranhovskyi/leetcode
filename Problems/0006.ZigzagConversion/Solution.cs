using System.Text;

namespace LeetCode.ZigzagConversion;

// https://leetcode.com/problems/zigzag-conversion/
/*
   Example 1:
   Input: s = "PAYPALISHIRING", numRows = 3
   Output: "PAHNAPLSIIGYIR"
   Explanation: 
   P   A   H   N
   A P L S I I G
   Y   I   R
   
   Example 2:
   Input: s = "PAYPALISHIRING", numRows = 4
   Output: "PINALSIGYAHRPI"
   Explanation:
   P     I    N
   A   L S  I G
   Y A   H R
   P     I
   Example 3:
   
   Input: s = "A", numRows = 1
   Output: "A"
 */

public class Solution
{
    public string Convert(string s, int numRows) {

        // Edge case: there's no zigzag, and with one row your direction logic would break.
        if (numRows == 1 || s.Length <= numRows)
            return s;

        // Make numRows empty buckets (strings), in the end we will combine them into one string
        List<StringBuilder> rowBuckets = new List<StringBuilder>(numRows); 
        for (int x = 0; x < numRows; x++)
        {
            rowBuckets.Add(new StringBuilder());
        }
        
        int currentRow = 0;
        int direction = -1; // -1 is down, 1 is up

        // For each character:
        for (int i = 0; i < s.Length; i++)
        {
            // 1. Add it to the current row's bucket.
            // 2. If you're on the top row or the bottom row, flip the direction.
            // 3. Move the row one step in the current direction.
            if (direction < 0)
            {
                rowBuckets[currentRow] = rowBuckets[currentRow].Append(s[i]);

                if (currentRow == numRows - 1)
                {
                    direction *= -1;
                    currentRow--;
                }
                else
                {
                    currentRow++;
                }
            }
            else if (direction > 0)
            {
                rowBuckets[currentRow] = rowBuckets[currentRow].Append(s[i]);

                if (currentRow == 0)
                {
                    direction *= -1;
                    currentRow++;
                }
                else
                {
                    currentRow--;
                }
            }
        }

        // Join the buckets from top to bottom and return the result.
        StringBuilder finalString = new StringBuilder(); 
        for (int j = 0; j < numRows; j++)
        {
             finalString.Append(rowBuckets[j]);
        }

        return finalString.ToString();
    }
}
