namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Inheritance: chart point adds category for multi-series system reports.
    /// </summary>
    public class SuperAdminReportChartPoint : AdminReportChartPoint
    {
        public string Category { get; set; }
    }
}
