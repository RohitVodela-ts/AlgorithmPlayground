using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpecialProjects
{
    internal class TwoSum
    {
        public int[] TwoSum_1(int[] nums, int target)
        {
            if(nums.Length == 0) return [];

            // Sorting the array to arrange all the items in ascending order.
            int[] copyArray = new int[nums.Length]; 
            Array.Copy(nums,copyArray,nums.Length);
            Array.Sort(copyArray);

            // Will consist the left most i.e. smallest number
            int leftPointer = 0;
            // Will consist the right most i.e. largest number.
            int rightPointer = copyArray.Length - 1;

            int num1 = 0;
            int num2 = 0;

            while (leftPointer < rightPointer)
            {
                int sum = copyArray[leftPointer] + copyArray[rightPointer];
                if(sum < target)
                {
                    leftPointer++;
                }
                else if(sum > target)
                {
                    rightPointer--;
                }
                else
                {
                    num1 = copyArray[leftPointer];
                    num2 = copyArray[rightPointer];
                    break;
                }
            }

            // declaring the result array.
            int[] result = new int[2];

            // Due to sorting an key finding if the array has same elements eg. [3,3] then this approach will fail.
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] == num1) result[0] = i;
                if (nums[i] == num2) result[1] = i;
            }
            return result;
        }

        public int[] TwoSum_2(int[] nums, int target) 
        {
            Dictionary<int,int> elementMappings = new Dictionary<int,int>();

            for (int i = 0; i < nums.Length; i++)
            {
                int complement = target - nums[i];

                if (elementMappings.ContainsKey(complement))
                {
                    return new[] { elementMappings[complement],i};
                }

                // we'll add the key only if not availalbe
                if (!elementMappings.ContainsKey(nums[i])){
                    elementMappings.Add(nums[i], i);
                }
               
            }

            throw new Exception("No Solution");
        }
    }
}
