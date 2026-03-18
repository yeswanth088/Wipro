using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.bl.mathfunc.Generic_classes.Events
{
    internal class Money
    {
        public delegate void Transaction(string msg,double amt);
        public event Transaction done;

        public void Withdraw(double amt)
        {
            Console.WriteLine("Money is in process");
            done?.Invoke("Amount withdrawn: ",amt);
        }
    }
}
