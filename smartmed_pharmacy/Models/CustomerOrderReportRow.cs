namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Inheritance: customer order row extends Report with order details.
    /// </summary>
    public class CustomerOrderReportRow : Report
    {
        public string CustomerName { get; set; }

        public int OrderID
        {
            get { return ReportID; }
            set { ReportID = value; }
        }

        public string Medicines { get; set; }

        public string OrderStatus { get; set; }

        public string DisplayAmount
        {
            get { return "Rs." + TotalAmount.ToString("0.##"); }
        }
    }
}
