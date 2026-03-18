using System;
using System.Collections.Generic;
using System.Text;

namespace Day12
{
    using System;

    public class ReportService
    {
        private readonly IReportFormatter _formatter;

        public ReportService(IReportFormatter formatter)
        {
            _formatter = formatter;
        }

        public void ProcessReport(string data)
        {
            string formatted = _formatter.Format(data);
            Console.WriteLine(formatted);
        }
    }
}
