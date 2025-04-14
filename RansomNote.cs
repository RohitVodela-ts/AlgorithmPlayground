using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpecialProjects
{
    internal class RansomNote
    {
        public class Solution
        {
            public bool CanConstruct(string ransomNote, string magazine)
            {

                if (ransomNote.Length > magazine.Length) return false;

                int[] charCounts = new int[26];

                foreach (char c in magazine)
                {
                    charCounts[c - 'a']++;
                }

                foreach (char c in ransomNote)
                {
                    int index = c - 'a';
                    if (charCounts[index] == 0)
                    {
                        return false;
                    }
                    charCounts[index]--;
                }

                return true;
            }
        }
    }
}
