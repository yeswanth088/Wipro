using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.bl.mathfunc
{
    internal class Area
    {
        private int len, brd;
        public Area(int l, int b)
        {
            len = l;
            brd = b;
        }
        public Area(int l)
        {
            len = l;
        }

        public void Cal()
        {
            if(len>=1 && len<=20)
            {
               Console.WriteLine("Square: "+len*len);
                
            }
            else
            {
                Console.WriteLine("Rectangle: "+len*brd);
                
            }
        }
    }
}
