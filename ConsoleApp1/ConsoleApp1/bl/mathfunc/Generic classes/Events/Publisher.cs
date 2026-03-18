using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.bl.mathfunc.Generic_classes.Events
{
    internal class Publisher
    {

        public delegate void Mydel(string y);

        public event Mydel eve;

        public void Mymeth(string y)
        {
            eve(y);
        }
    }
}
