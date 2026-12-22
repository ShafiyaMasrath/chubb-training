using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class ReportService
    {
        public void GenerateReport(IReport report)
        {
            report.GenerateReport();
        }
    }
}
