using System;
using System.Collections.Generic;

namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Inheritance: MedicineItem extends PharmacyProduct with dosage and pricing.
    /// </summary>
    public class MedicineItem : PharmacyProduct
    {
        public string Dosage { get; set; }
        public int StockQuantity { get; set; } = 100;
        public DateTime ExpiryDate { get; set; } = new DateTime(2027, 12, 31);
        public List<MedicinePriceOption> PriceOptions { get; set; } = new List<MedicinePriceOption>();
    }
}
