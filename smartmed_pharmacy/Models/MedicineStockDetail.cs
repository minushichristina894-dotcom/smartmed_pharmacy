using System;

namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: medicine input/output for admin CRUD form.
    /// </summary>
    public class MedicineStockDetail
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Dosage { get; set; }
        public decimal SellingPrice { get; set; }
        public string BuyType { get; set; }
        public int CurrentStock { get; set; }
        public int MinimumStockLevel { get; set; }
        public string Supplier { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}
