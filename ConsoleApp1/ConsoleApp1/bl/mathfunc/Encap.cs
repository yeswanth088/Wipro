using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.bl.mathfunc
{
    internal class Encap
    {
        private string Entry;
        
        public Encap(string msg)
        {
           
            Entry = msg; 
        }
        
       public string Stat()
        {
            if (Entry == "Single")
            {
                return "Entry accessed";
            }
            else
                {
                    return "Entry denied";
                }

        }
    }
}
