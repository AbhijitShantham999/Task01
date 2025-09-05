using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RS_Task01
{
    internal class task01
    {
        public string Anagarm(string inpt1,string inpt2)
        {
            if (inpt1.Length != inpt2.Length)
            {
                return "Not a Anagram";
            }

            for (int i = 0; i < inpt1.Length;i++)
            {
                if (!inpt2.Contains(inpt1[i]))
                {
                    return "Not a Anagram";
                }
            }

            return $"{inpt1},{inpt2} is a Anagram";
        }
    }
        internal class Program
        {
            static void Main(string[] args)
            {
                task01 t1 = new task01();
            Console.WriteLine(t1.Anagarm("hello","leloh"));

            }
        }
    }

