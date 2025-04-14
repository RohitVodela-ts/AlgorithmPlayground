using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpecialProjects
{
    internal class ValidAnagram
    {
        public bool IsAnagram(string s, string t)
        {

            if(string.IsNullOrEmpty(s) || string.IsNullOrEmpty(t)) return false;

            string orginStr = s.ToLower();
            string reqStr = t.ToLower();

            int[] charArr = new int[26];

            // Iterate over the origin string and increment the indexes of their ascii char
            foreach(char c in orginStr)
            {
                charArr[c - 'a']++;
            }
            
            // Iterate over the required string and decrement the indexes of their ascii char
            foreach(char c in orginStr)
            {
                charArr[c - 'a']--;
            }

            // Now go through the strings and if there is any item with count > 0 then it's not a valid anagram so return false.
            foreach(var charCount in charArr)
            {
                if(charCount != 0)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
