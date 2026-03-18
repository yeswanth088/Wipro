using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.bl.mathfunc.Generic_classes
{
    internal class DoctorCrud
    {
        public static Doctor AddDoctor()
        {
            Doctor d = new Doctor();
            Console.WriteLine("Enter id : ");
            d.id = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter name: ");
            d.name = Console.ReadLine();
            Console.WriteLine("Enter specialization: ");
            d.special = Console.ReadLine();
            return d;
        }
    }
}
