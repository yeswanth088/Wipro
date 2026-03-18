using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.bl.mathfunc
{

    
       
    internal class Practice
    {

       public void Agecheck(byte age)
        {
            string msg = age < 3 ? "hey small guy" : age < 10 && age > 3 ? "hey kid" : age > 18 ? "hey big guy" : age > 10 && age < 18 ? "hey teen" : "invalid";

            Console.WriteLine(msg);
        }
        
    }
}
