namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Abstraction: base pharmacy product with shared stock fields.
    /// </summary>
    public abstract class PharmacyProduct : StoreItem
    {
        public int MinimumStockLevel { get; set; } = 30;
        public string BuyType { get; set; } = "Strip";
    }
}
