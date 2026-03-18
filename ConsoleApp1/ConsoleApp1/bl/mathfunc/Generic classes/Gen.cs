using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.bl.mathfunc.Generic_classes
{
    internal class Gen<t>
    {
        public void Meth(t z)
        {
            if (z.GetType() == typeof(string))
            {
                Console.WriteLine("Email");
            }
            else
            {
                Console.WriteLine("SMS");
            }
        }
    }
}
