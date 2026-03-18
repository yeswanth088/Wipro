
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.bl.mathfunc
{
    internal class Art
    {
        public int Calc(ref int x, int y)
        {
            x += 5;
            int r = x * y;
            return r;
        }
    }

}


