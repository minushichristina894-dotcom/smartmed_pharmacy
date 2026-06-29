namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: one customer row for admin DataGridView display.
    /// </summary>
    public class AdminCustomerRow
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Status { get; set; }
    }

}
