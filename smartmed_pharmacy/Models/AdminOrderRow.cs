namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: one order row for admin DataGridView display.
    /// </summary>
    public class AdminOrderRow
    {
        public int Id { get; set; }
        public string Customer { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public string Date { get; set; }
    }

}
