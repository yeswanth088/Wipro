using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.bl.mathfunc.Generic_classes.exceptions
{
    internal class Myexp: Exception
    {
        public Myexp(string msg):base(msg) { }
    }
}
            
