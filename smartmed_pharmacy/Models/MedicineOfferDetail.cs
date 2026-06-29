namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: combines medicine, price option, and promotion for the offers page.
    /// </summary>
    public class MedicineOfferDetail
    {
        public Promotion Promotion { get; set; }
        public MedicineItem Medicine { get; set; }
        public MedicinePriceOption PriceOption { get; set; }

        public decimal OriginalPrice
        {
            get { return PriceOption != null ? PriceOption.UnitPrice : 0m; }
        }

        public decimal FinalPrice
        {
            get
            {
                if (Promotion == null)
                {
                    return OriginalPrice;
                }

                return Promotion.CalculateFinalPrice(OriginalPrice);
            }
        }

        public string DiscountLabel
        {
            get
            {
                if (Promotion == null)
                {
                    return "0% OFF";
                }

                return Promotion.DiscountPercentage.ToString("0.##") + "% OFF";
            }
        }
    }
}
