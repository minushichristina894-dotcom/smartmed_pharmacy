namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: recent order row for admin dashboard table.
    /// </summary>
    public class AdminRecentOrder
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; }
        public decimal Amount { get; set; }
        public string StatusLabel { get; set; }

        public string DisplayOrderId
        {
            get { return "#" + OrderId; }
        }

        public string DisplayAmount
        {
            get { return "Rs." + Amount.ToString("0.##"); }
        }
    }
}
