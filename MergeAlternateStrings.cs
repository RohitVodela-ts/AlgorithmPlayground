using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpecialProjects
{
    internal class MergeAlternateStrings
    {
        // Optimized Solution
        public string MergeAlternately(string word1, string word2)
        {

            if (word1 == null || word2 == null) return "";

            StringBuilder response = new StringBuilder();
            int i = 0;
            int j = 0;
            int length1 = word1.Length;
            int length2 = word2.Length;

            while (i < length1 || i < length2)
            {
                if (i < length1) { response.Append(word1[i]); }
                if (j < length2) { response.Append(word2[i]); }

                i++;
                j++;
            }
            return response.ToString();
        }

        // Brute Force approach (Solved by my own)
        public string MergeAlternately_M1(string word1, string word2)
        {

            if (word1 == null || word2 == null) return "";


            StringBuilder response = new StringBuilder();

            for (int i = 0; i < word1.Length; i++)
            {
                //Console.WriteLine($"{string1[i]}");
                response.Append(word1[i]);

                if (i < word2.Length)
                {
                    response.Append(word2[i]);
                }

                //ab
                //pqrs
                //apbq -> i =2

                if (i == word1.Length - 1)
                {
                    for (int j = i + 1; j < word2.Length; j++)
                    {
                        response.Append(word2[j]);
                    }
                }
            }
            
            Console.WriteLine($"{response.ToString()}");
            return response.ToString();


        }
    }
}
