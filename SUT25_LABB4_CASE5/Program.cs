using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SUT25_LABB4_CASE5
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int i = 1;

            switch (i)
            {
                // Case 1 needs a condition and a break line
                case 1:
                    Console.WriteLine("One");
                    break;

                case 2:
                    Console.WriteLine("Two");
                    break;
                default:
                    Console.WriteLine("Other");
                    break;
            }

        }
    }
}
