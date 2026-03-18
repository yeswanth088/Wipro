using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.bl.mathfunc.Generic_classes.Events
{
    internal class Display
    {
        public void Show(string msg,double amt)
        {
            Console.WriteLine(msg+" "+amt);
        }
    }
}
