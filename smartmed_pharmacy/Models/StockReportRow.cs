namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: one stock row for the Stock Report table.
    /// </summary>
    public class StockReportRow
    {
        public string MedicineName { get; set; }

        public int CurrentStock { get; set; }

        public string StockStatus { get; set; }

        public string ExpiryDate { get; set; }

        public bool IsExpired { get; set; }

        public bool IsLowStock { get; set; }
    }
}
