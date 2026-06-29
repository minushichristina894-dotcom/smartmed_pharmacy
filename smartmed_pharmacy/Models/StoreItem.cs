namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Abstraction + Inheritance: base store item for common product details.
    /// </summary>
    public abstract class StoreItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Supplier { get; set; }
        public bool IsAvailable { get; set; }
        public int ExpiryYear { get; set; }
    }
}
