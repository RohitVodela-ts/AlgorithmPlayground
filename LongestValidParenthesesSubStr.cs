using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpecialProjects
{
    internal class LongestValidParenthesesSubStr
    {
        /// <summary>
        /// This class contains a method to find the length of the longest valid (well-formed) parentheses substring.
        /// </summary>

        /// <summary>
        /// Finds the length of the longest valid (well-formed) parentheses substring in the given string.
        /// 
        /// The algorithm uses a stack to keep track of indices of unmatched parentheses. It ensures that
        /// valid substrings are calculated by maintaining the difference between the current index and
        /// the index at the top of the stack.
        /// 
        /// Time Complexity: O(n), where n is the length of the string.
        /// Space Complexity: O(n), due to the stack usage.
        /// </summary>
        /// <param name="s">The input string containing only '(' and ')'.</param>
        /// <returns>The length of the longest valid parentheses substring.</returns>
        public int LongestValidParentheses(string s)
        {
            int maxLength = 0; // Variable to store the maximum length of valid parentheses substring
            Stack<int> stack = new Stack<int>(); // Stack to store indices of unmatched parentheses
            stack.Push(-1); // Initialize stack with -1 to handle edge cases (e.g., valid substring at the start)

            // Iterate through the string
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '(')
                {
                    // Push the index of '(' onto the stack
                    stack.Push(i);
                }
                else
                {
                    // Pop the top of the stack (matching '(' or initial -1)
                    stack.Pop();

                    if (stack.Count == 0)
                    {
                        // If the stack is empty, push the current index to mark the start of a new potential substring
                        stack.Push(i);
                    }
                    else
                    {
                        // Calculate the length of the current valid substring
                        maxLength = Math.Max(maxLength, i - stack.Peek());
                    }
                }
            }

            return maxLength; // Return the maximum length of valid parentheses substring
        }

    }
}
