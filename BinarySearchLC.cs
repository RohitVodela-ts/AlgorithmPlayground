using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpecialProjects
{
    internal class BinarySearchLC
    {
        //Input: nums = [-1,0,3,5,9,12], target = 9
        //Output: 4
        //Explanation: 9 exists in nums and its index is 4
        public int Search(int[] nums, int target)
        {
            if (nums.Length == 0) return 0;

            int low = 1;
            int high = nums.Length - 1;
            int mid;

            while (low <= high) 
            {
                mid = low + (high - low) / 2;

                if(nums[mid] == target)
                {
                    return mid;
                }
                else if(nums[mid] < target)
                {
                    low = mid + 1;
                }
                else
                {
                    high = mid - 1;
                }
            }


            return -1;
        }
    }
}
