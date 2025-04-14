using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SpecialProjects
{
    internal class SymmetricIntergerCount
    {
        public int CountSymmetricIntegers(int low, int high)
        {
            int res = 0;
            for (int i = low; i <= high; i++)
            {
                // Checking if there are even numbers available
                if (i.ToString().Length % 2 == 0)
                {
                    //ABCD - 4; midpoint = 
                    //0123
                    //ABCDEF - 6
                    //012345
                    // Will take the substring of first half and second half.

                    //
                    string currentNum = i.ToString();
                    int midPoint = currentNum.Length / 2;
                    var firstHalf = currentNum.Substring(0, midPoint);
                    var secondHalf = currentNum.Substring(midPoint);
                    // Now we have first and second halfs, we take the sum, check if equal.
                    // if equal, increment the counter and move on.
                    // since the constraint says high <= 104 i.e. 10000 
                    // means 9999 is the max we'll ever have.
                    // so we'll check if the split string is 2 characters long, if yes then use [0] [1]
                    // if 1 character long, convert to int and calculate the sum.

                    //Console.WriteLine($"HI - {firstHalf} | {secondHalf}");
                    if (firstHalf.Length == 2 && secondHalf.Length == 2)
                    {
                        int firstHalfSum = Convert.ToInt32(firstHalf[0].ToString()) + Convert.ToInt32(firstHalf[1].ToString());
                        //    Console.WriteLine( "SUM? WHAT ?" + Convert.ToInt32(firstHalf[0]));
                        int secondHalfSum = Convert.ToInt32(secondHalf[0].ToString()) + Convert.ToInt32(secondHalf[1].ToString());
                        res = firstHalfSum == secondHalfSum ? res + 1 : res;
                    }
                    else if (firstHalf.Length == 1 && secondHalf.Length == 1)
                    {
                        res = firstHalf == secondHalf ? res + 1 : res;
                    }

                }
            }
            GC.Collect();
            return res;
        }
    }
}
