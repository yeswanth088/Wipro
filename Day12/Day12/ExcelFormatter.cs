using System;
using System.Collections.Generic;
using System.Text;

namespace Day12
{
    public class ExcelFormatter : IReportFormatter
    {
        public string Format(string data)
        {
            return "Excel Format: " + data;
        }
    }
}
