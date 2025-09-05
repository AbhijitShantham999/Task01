using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RS_Task01
{
    internal class task01
    {
        public bool PrimeNum(int num)
        {
            if (num == 0)
            {
                Console.WriteLine("Enter number > 0");
                return false;
            }
            else if (num == 1)
            {
                return false;
            }
            else if (num == 2)
            {
                return true;

            }
            for (int i = 3; i < num; i++)
            {
                if (num % i == 0)
                {
                    return false;
                }
            }
            return true;
        }
        internal class Program
        {
            static void Main(string[] args)
            {
                task01 t1 = new task01();
                Console.WriteLine(t1.PrimeNum(11));

            }
        }
    }
}
