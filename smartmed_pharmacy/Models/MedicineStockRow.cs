namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: one stock row for admin DataGridView display.
    /// </summary>
    public class MedicineStockRow
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public int Stock { get; set; }
        public int Min { get; set; }
        public string Status { get; set; }
    }
}
