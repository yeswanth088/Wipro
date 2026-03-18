using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.bl.mathfunc
{
    internal class Arithmatic_op
    {
        public int Calc(int x, int y)
        {
            int r = x * y;
            return r;
        }
    }
    class P
    {
        static void main(string[] args)
        {
            Arithmatic_op op = new Arithmatic_op();
            int v = op.Calc(3, 4);
            Console.WriteLine(v);
            if(v>10 && v<50)
            {
                Console.WriteLine("The amount is negligable");
            }
            else if(v>50 || v < -500)
            {
                Console.WriteLine("cros check");
            }
        }

    }
}

