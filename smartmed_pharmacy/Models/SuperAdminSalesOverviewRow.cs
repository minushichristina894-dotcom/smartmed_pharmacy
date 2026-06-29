namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: monthly sales row for system sales overview report.
    /// </summary>
    public class SuperAdminSalesOverviewRow
    {
        public string Month { get; set; }

        public decimal Revenue { get; set; }

        public int OrderCount { get; set; }

        public string DisplayRevenue
        {
            get { return "Rs." + Revenue.ToString("N0"); }
        }
    }
}
