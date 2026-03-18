using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.bl.mathfunc.Generic_classes
{
    internal class Ex_Delicate
    {
        public int sq(int x)
        {
            return x*x; 
        }
        public int dob(int x)
        {
            return x +x;
        }

        public void cube(int x)
        {
            Console.WriteLine(x*x*x);
        }

        public void quad(int x)
        {
            Console.WriteLine(x * x * x*x);
        }
        public bool Eligible(int x)
        {
            if(x>80)
            {
                return true;
            }
            else
            {
                
                    return false;
                
            }
        }

        public void Mymethod(int x)
        {
            Console.WriteLine(x*x);
        }
    }
}
