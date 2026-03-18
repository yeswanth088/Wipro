using System;
using Day12;

class Program
{
    static void Main()
    {
        
        var generator = new ReportGenerator();
        var saver = new ReportSaver();
        string data = generator.GenerateReport();
        saver.Save(data);

        
        IReportFormatter formatter = new PdfFormatter();
        var service = new ReportService(formatter);
        service.ProcessReport("Report Data");

       
        Report report = new SalesReport();
        Console.WriteLine(report.GetContent());

        
        IPrintable printable = new PrintableReport();
        printable.Print();

        // Singleton Demo
        Logger logger1 = Logger.Instance;
        Logger logger2 = Logger.Instance;

        logger1.Log("Singleton Working");
        Console.WriteLine(object.ReferenceEquals(logger1, logger2));
    }
}