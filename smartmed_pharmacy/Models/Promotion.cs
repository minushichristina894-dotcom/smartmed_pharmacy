namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Inheritance: Promotion extends DiscountOffer with percentage discount logic.
    /// </summary>
    public class Promotion : DiscountOffer
    {
        public override decimal CalculateFinalPrice(decimal originalPrice)
        {
            decimal discountAmount = originalPrice * (DiscountPercentage / 100m);
            return originalPrice - discountAmount;
        }
    }
}
