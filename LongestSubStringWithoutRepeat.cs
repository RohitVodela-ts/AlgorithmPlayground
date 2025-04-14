using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SpecialProjects
{
    internal class LongestSubStringWithoutRepeat
    {

        /*
         * abcabcxyz
         * right -> 0, left -> 0
         * first iteration right -> 0, nothing available in charset, add a into set
         * second iteration right -> 1, b not available in charset, add b into set
         * third iteration right -> 2, c not available in the charset, add c into the set (maxSize is set as 3)
         * fourth iteration right -> 3, we encounter a again, which is availalble in the set, so we remove it and incerment left. left = 1
         * fifth iteration right -> 3, we encounter b again, which is available in the set, so we remove it and increment left, left = 2
         * sixth iteration right -> 3, we encounter c again, which is available int the set, so we remove it and increment left, left = 3
         * seventh iteration right -> 3, we encounter a and our set is empty, so we add it and increment right and maxSize, right = 4, maxSize = 1
         * eigth iteration right -> 4, we encounter b and our set doesn't have b, so we add it and increment right and maxSize, right = 5, maxSize = 2
         * ninth iteration right -> 5, we encounter c and our set doesn't have c, so we add it and increment right and maxSize, right = 6, maxSize = 3
         * 10th iteration right -> 6, we encounter x and our set doesn't have x, so we add it and increment right and maxSize, right = 7, maxSize = 4
         * 11th iteration right -> 7, we encounter y and our set doesn't have y, so we add it and increment right and maxSize, right = 8, maxSize = 5
         * 12th iteration right -> 8, we encounter z and our set doesn't have z, so we add it and increment right and maxSize, right = 9, maxSize = 6
        */
        public int LengthOfLongestSubstring(string s)
        {
            int right = 0;
            int left = 0;
            int maxSize = 0;
            HashSet<char> chars = new HashSet<char>();

            while (right < s.Length)
            {
                if (!chars.Contains(s[right]))
                {
                    chars.Add(s[right]);
                    right++;
                    maxSize = Math.Max(s.Length, right - left);
                }
                else
                {
                    chars.Remove(s[left]);
                    left++;
                }
            }

            return maxSize;
        }

        #region "Console Execution Log for hashSet Approach"
        /*
         * Right Value - 0
           Included a into chars and incremented right
           Max Value Available 1
           Right Value - 1
           Included b into chars and incremented right
           Max Value Available 2
           Right Value - 2
           Included c into chars and incremented right
           Max Value Available 3
           Left Value - 0, a found in chars, so removing it.
           Left value after decrementing 1
           Right Value - 3
           Included a into chars and incremented right
           Max Value Available 3
           Left Value - 1, b found in chars, so removing it.
           Left value after decrementing 2
           Right Value - 4
           Included b into chars and incremented right
           Max Value Available 3
           Left Value - 2, c found in chars, so removing it.
           Left value after decrementing 3
           Right Value - 5
           Included c into chars and incremented right
           Max Value Available 3
           Right Value - 6
           Included x into chars and incremented right
           Max Value Available 4
           Right Value - 7
           Included y into chars and incremented right
           Max Value Available 5
           Right Value - 8
           Included z into chars and incremented right
           Max Value Available 6
         * 
         */
        #endregion

        // Dictionary Approach
        public int LengthOfLongestSubstring_V2(string s)
        {
            // Dictionary to store the index of characters in the current window (key: character, value: index)
            Dictionary<char, int> charIndexMap = new Dictionary<char, int>();

            int maxLength = 0; // The length of the longest substring without repeating characters
            int start = 0;     // The starting index of the sliding window

            for (int end = 0; end < s.Length; end++)
            {
                char currentChar = s[end];

                // If the character is already in the dictionary and its index is within the current window
                if (charIndexMap.ContainsKey(currentChar) && charIndexMap[currentChar] >= start)
                {
                    // Move the start to the right of the last occurrence of currentChar
                    start = charIndexMap[currentChar] + 1;
                }

                // Add/update the character's index in the dictionary
                charIndexMap[currentChar] = end;

                // Update the max length of the substring
                maxLength = Math.Max(maxLength, end - start + 1);
            }

            return maxLength;
        }
    }
}
