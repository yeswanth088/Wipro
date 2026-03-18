using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.bl.mathfunc
{
    internal class Exercise
    {
        public int[] Mat(int n)
        {
            int[] a = new int[3];
            a[0] = n * n;
            a[1] = n * n*n;
            a[2] = n * n*n*n;
            Console.WriteLine("Square: "+a[0]);
            Console.WriteLine("Cube: "+a[1]);
            Console.WriteLine("Quad: "+a[2]);
            
            return a ;
        }
    }
}
