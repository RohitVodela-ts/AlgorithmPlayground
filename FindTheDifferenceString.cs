using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpecialProjects
{
    internal class FindTheDifferenceString
    {
        public char FindTheDifference(string s, string t)
        {

            int result = 0;

            // XOR for s
            foreach (char c in s)
            {
                result ^= c;
            }

            // XOR for t
            foreach (char c in t)
            {
                result ^= c;
            }

            // returning the result
            return (char)result;

        }
    }
}
