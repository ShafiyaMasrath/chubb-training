using ConsoleApp1;

Console.WriteLine("Hello, World!");
ReportService reportService = new ReportService();
reportService.GenerateReport(new pdfReport());
reportService.GenerateReport(new excelReport());
reportService.GenerateReport(new CSVReport());
