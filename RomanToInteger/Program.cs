using System;

namespace RomanToInteger
{
    
    public class Solution {
        static void Main()
        {
            RomanToInt("IV");
        }
        
        static int RomanToInt(string s)
        {
            char[] algArr = s.ToCharArray();
            char[] algarismos = new char[7] { 'I', 'V', 'X', 'L', 'C', 'D', 'M' };
            int[] valores = new int[7] { 1, 5, 10, 50, 100, 500, 1000 };
            var sum = 0;

            for (var i = 0; i < algArr.Length; i++)
            {
                for (var j = 0; j < algarismos.Length; j++)
                {
                    if (!(i < algArr.Length))
                    {
                        return sum;
                    } else if (algArr[i + 1] <= algArr.Length && algarismos[j + 1] < algarismos.Length)
                    {
                        sum -= Array.IndexOf(valores, valores[j]) == 0 ? 0 : valores[j - 1] ;
                    }
                    else
                    {
                        sum += valores[j];
                    }
                }
            }

            Console.WriteLine(sum);
            
            return sum;
        }
    }
}