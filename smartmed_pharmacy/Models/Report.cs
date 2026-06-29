using System;

namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: base report header stored for every generated admin report.
    /// </summary>
    public class Report
    {
        public int ReportID { get; set; }

        public string ReportType { get; set; }

        public DateTime Date { get; set; }

        public decimal TotalAmount { get; set; }
    }
}
