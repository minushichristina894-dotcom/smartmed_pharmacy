using System;

namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Abstraction: base discount contract with shared promotion fields.
    /// </summary>
    public abstract class DiscountOffer
    {
        public int PromotionId { get; set; }
        public int MedicineId { get; set; }
        public decimal DiscountPercentage { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public bool IsActive(DateTime referenceDate)
        {
            return referenceDate.Date >= StartDate.Date && referenceDate.Date <= EndDate.Date;
        }

        /// <summary>OOP - Polymorphism: each discount type can calculate price differently.</summary>
        public abstract decimal CalculateFinalPrice(decimal originalPrice);
    }
}
