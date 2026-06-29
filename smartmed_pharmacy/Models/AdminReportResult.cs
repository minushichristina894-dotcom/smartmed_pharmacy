using System.Collections.Generic;

namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: full report package returned to the Reports form.
    /// </summary>
    public class AdminReportResult
    {
        public Report Header { get; set; }

        public AdminReportSummary Summary { get; set; }

        public List<AdminReportChartPoint> ChartPoints { get; set; } = new List<AdminReportChartPoint>();

        public List<SalesReportRow> SalesRows { get; set; } = new List<SalesReportRow>();

        public List<StockReportRow> StockRows { get; set; } = new List<StockReportRow>();

        public List<CustomerOrderReportRow> CustomerOrderRows { get; set; } = new List<CustomerOrderReportRow>();

        public string ChartTitle { get; set; }

        public string TableTitle { get; set; }
    }
}
