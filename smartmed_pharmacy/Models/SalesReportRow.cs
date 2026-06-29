namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Inheritance: sales line inherits Report for shared report fields.
    /// </summary>
    public class SalesReportRow : Report
    {
        public string Medicine { get; set; }

        public int Quantity { get; set; }

        public string DisplayDate
        {
            get { return Date.ToString("dd/MM"); }
        }

        public string DisplayAmount
        {
            get { return "Rs." + TotalAmount.ToString("0.##"); }
        }
    }
}
