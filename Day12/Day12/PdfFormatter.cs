using System;
using System.Collections.Generic;
using System.Text;

namespace Day12
{
    public class PdfFormatter : IReportFormatter
    {
        public string Format(string data)
        {
            return "PDF Format: " + data;
        }
    }
}
