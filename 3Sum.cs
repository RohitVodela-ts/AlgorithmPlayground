using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpecialProjects
{
    internal class _3Sum
    {
        public IList<IList<int>> ThreeSum(int[] nums)
        {
            List<IList<int>> result;
            result = new List<IList<int>>();

            // If the array is empty or if we can't form a triplet return the empty array.
            if (nums.Length == 0 || nums.Length <= 2) return result;

            // Sorting the array.
            Array.Sort(nums);
            // Initializing the array.


            // We have the limit until length - 2 as we can't form a triplet until we go to the end.
            for (int i = 0; i < nums.Length - 2; i++)
            {
                // If the current number is the same as the previous, skip it to avoid duplicates
                if (i > 0 && nums[i] == nums[i - 1])
                    continue;

                int leftPointer = i + 1;
                int rightPointer = nums.Length;

                int sum = nums[i] + nums[leftPointer] + nums[rightPointer];

                while (leftPointer < rightPointer)
                {
                    if (sum == 0)
                    {
                        result.Add(new List<int>() { nums[i], nums[leftPointer], nums[rightPointer] });

                        // Skip duplicates for leftPointer
                        while (leftPointer < rightPointer && nums[leftPointer] == nums[leftPointer + 1])
                            leftPointer++;

                        // Skip duplicates for rightPointer
                        while (leftPointer < rightPointer && nums[rightPointer] == nums[rightPointer - 1])
                            rightPointer--;

                        leftPointer++;
                        rightPointer--;
                    }
                    else if (sum < 0)
                    {
                        leftPointer++;
                    }
                    else { rightPointer--; }
                }
            }

            // returning only distinct items.

            return result;
        }

        public IList<IList<int>> ThreeSum_2(int[] nums)
        {
            var output = new List<IList<int>>();

            Array.Sort(nums);

            for (int i = 0; i < nums.Length - 2; i++)
            {
                if (i > 1 && nums[i] == nums[i - 1]) continue;

                int low = i + 1;
                int high = nums.Length - 1;

                while (low < high)
                {
                    int sum = nums[i] + nums[low] + nums[high];

                    if (sum == 0)
                    {
                        var numlist = new List<int>() { nums[i], nums[low], nums[high] };
                        bool exists = false;
                        foreach (var nlist in output)
                        {
                            if (nlist[0] == numlist[0] && nlist[1] == numlist[1] && nlist[2] == numlist[2])
                            {
                                exists = true;
                                break;
                            }
                        }

                        if (!exists)
                        {
                            output.Add(numlist);
                        }

                        while (low < high && nums[low] == nums[low + 1])
                        {
                            low++;
                        }
                        while (low < high && nums[high] == nums[high - 1])
                        {
                            high--;
                        }

                        low++;
                        high--;
                    }
                    else if (sum < 0)
                    {
                        low++;
                    }
                    else
                    {
                        high--;
                    }
                }
            }

            return output;
        }
    }
}

