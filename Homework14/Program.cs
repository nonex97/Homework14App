// Create a console app that loops from 1 to 100. Throw an exception on 73. Use a breakpoint to break before the breaking situation.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SimpleLoop();
            Console.ReadLine();
        }

        private static void SimpleLoop()
        {
            for (int i = 1; i <= 100; i++)
            {
                if (i == 73)
                {
                    throw new Exception("There was an error.");

                }
            }
        }
    }
}
