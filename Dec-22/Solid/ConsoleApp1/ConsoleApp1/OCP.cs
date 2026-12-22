interface IReport
{
    void GenerateReport();
}
class pdfReport : IReport
{
    public void GenerateReport()
    {
        Console.WriteLine("Hello, World!");
    }
}
class excelReport : IReport
{
    public void GenerateReport()
    {
        Console.WriteLine("Hello, World!");
    }
}
class CSVReport : IReport
{
    public void GenerateReport()
    {
        Console.WriteLine("Hello, World!");
    }
}