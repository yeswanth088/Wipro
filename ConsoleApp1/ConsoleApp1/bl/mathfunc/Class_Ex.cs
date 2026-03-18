using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.bl.mathfunc
{
    internal class Class_Ex
    {
        public Class_Ex(int x)
        {
            x = x + 5;
            Console.WriteLine(x);
        }
        public void Exp()
        {
            Console.WriteLine("Reference to console 1");
        }
        
    }

    internal class Class2
    {
        public Class2(int x, string y)
        {
            Console.WriteLine(x + " " + y);
        }
    }

    internal class Class3
    {
        public Class3(int x = 10, string y = "Yeswanth vidavaluru")
        {
            {
                Console.WriteLine(x + " " + y);
            }
        }
    }
}
