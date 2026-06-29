using System.Collections.Generic;

namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: full system report package for the Super Admin Reports form.
    /// </summary>
    public class SuperAdminReportResult
    {
        public SuperAdminSystemReport Header { get; set; }

        public SuperAdminReportSummary Summary { get; set; }

        public List<SuperAdminReportChartPoint> ChartPoints { get; set; } = new List<SuperAdminReportChartPoint>();

        public List<SuperAdminAdminActivityRow> AdminActivityRows { get; set; } = new List<SuperAdminAdminActivityRow>();

        public List<SuperAdminOrderSummaryRow> OrderSummaryRows { get; set; } = new List<SuperAdminOrderSummaryRow>();

        public List<SuperAdminCustomerGrowthRow> CustomerGrowthRows { get; set; } = new List<SuperAdminCustomerGrowthRow>();

        public List<SuperAdminSalesOverviewRow> SalesOverviewRows { get; set; } = new List<SuperAdminSalesOverviewRow>();

        public string ChartTitle { get; set; }

        public string DetailTitle { get; set; }
    }
}
