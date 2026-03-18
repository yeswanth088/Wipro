using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.bl.mathfunc.Generic_classes
{
    internal class Ex_Thread
    {
        public void Even()
        {
            
            for(int i=0;i<=100;i+=2)
            {
                Console.WriteLine(i);
            }
        }
        public void Odd()
        {
            for(int i = 1; i <=100; i += 2)
            {
                Console.WriteLine(i);
            }
        }


    }
}
