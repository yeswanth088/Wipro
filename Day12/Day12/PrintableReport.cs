using System;
using System.Collections.Generic;
using System.Text;

namespace Day12
{
    using System;

    public class PrintableReport : IPrintable
    {
        public void Print()
        {
            Console.WriteLine("Printing Report...");
        }
    }
}
