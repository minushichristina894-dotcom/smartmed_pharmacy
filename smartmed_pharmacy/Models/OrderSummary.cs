namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: grouped totals for the cart checkout summary.
    /// </summary>
    public class OrderSummary
    {
        public int TotalItems { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Discount { get; set; }
        public decimal FinalTotal { get; set; }
    }
}
