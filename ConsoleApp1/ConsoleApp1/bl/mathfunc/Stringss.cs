using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.bl.mathfunc
{
    internal class Stringss
    {
        static void main(string[] args)
        {
            string f = "Yeswanth";
            string l = "Vidavaluru";
            Console.WriteLine(f+" "+l);
            Console.WriteLine($"{f} {l}");
            Console.WriteLine("{0} {1}",f,l);//place holders
            string p = @"c:\videos\newline";
            Console.WriteLine(p);

        }
    }
}
