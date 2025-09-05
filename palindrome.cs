using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RS_Task01
{
    internal class task01
    {
        public string palindrome(string input)
        {
            string revstr = "";

            for (int i = input.Length-1; i >= 0; i--)
            {
                revstr += input[i];
            }

            if (input != revstr)
            {
                return $"{input} is not a palindrome";
            }

            return $"{input} is a palindrome";
        }
    }
        internal class Program
        {
            static void Main(string[] args)
            {
                task01 t1 = new task01();
                Console.WriteLine(t1.palindrome("hello"));

            }
        }
    }

