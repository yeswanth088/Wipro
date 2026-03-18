using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.bl.mathfunc
{
    public class Inheritance
    {
        public virtual void Dis()
        {
            Console.WriteLine("You have no discount");
        }

        public virtual void Spec()
        {
            throw new NotImplementedException();
        }
    }

    public class Hyundai : Inheritance
    {
        public override void Dis()
        {
            Console.WriteLine("Yo have 10% deiscount");

        }
        public override void Spec()
        {
            Console.WriteLine("Segment King");
        }
    }
    public class Nexa : Inheritance {

        public override void Dis() {
            Console.WriteLine("You have 30% discount");
        
        }
        public override void Spec()
        {
            Console.WriteLine("Segment dumb");
        }
    }
}
