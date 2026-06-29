namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: order summary row for system-wide order report.
    /// </summary>
    public class SuperAdminOrderSummaryRow
    {
        public string Period { get; set; }

        public int TotalOrders { get; set; }

        public int CompletedOrders { get; set; }

        public int PendingOrders { get; set; }

        public decimal Revenue { get; set; }

        public string DisplayRevenue
        {
            get { return "Rs." + Revenue.ToString("N0"); }
        }
    }
}
