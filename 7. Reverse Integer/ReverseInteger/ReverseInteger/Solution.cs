namespace ReverseInteger;

public class Solution 
{
    public int Reverse(int x) 
    {
        int output = 0;
        List<int> outputList = new List<int>();
        int multiplier = x < 0 ? -1 : 1; 

        while (x / 10 >= 0 && x % 10 != 0)
        {
            int leftover = x % 10;
            outputList.Add(leftover);
            x /= 10;
        }

        int outputListLength = outputList.Count;
        for (int j = 0; j < outputList.Count; j++)
        {
            outputListLength -= 1;
            output += outputList[j] * (int)Math.Pow(10, outputListLength);
        }
        
        return output * multiplier;
    }
}