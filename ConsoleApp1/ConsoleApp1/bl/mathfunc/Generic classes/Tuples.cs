using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.bl.mathfunc.Generic_classes
{
    internal class Tuples
    {
        public (string name, int age) Per()
        {
            return ("Yeswanth", 22);
        }

        public (int sum, int prod) Calc(int a,int b)
        {
            return ((a + b), (a * b));
        }
        
    }
}
