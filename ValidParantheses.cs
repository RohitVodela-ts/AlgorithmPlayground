using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpecialProjects
{
    internal class ValidParantheses
    {
        public bool IsValid(string s)
        {
            Stack<Char> stack = new Stack<Char>();

            foreach (char c in s)
            {
                if (c == '(')
                    stack.Push(')');
                else if (c == '[')
                    stack.Push(']');
                else if (c == '{')
                    stack.Push('}');
                else if(stack.Count == 0 || stack.Pop() != c)
                {
                    return false;
                }
           
            }
            return stack.Count == 0;
        }
    }
}
