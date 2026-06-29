namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: keeps one medicine pack option with its unit price.
    /// </summary>
    public class MedicinePriceOption
    {
        public string OptionName { get; set; }
        public string UnitDescription { get; set; }
        public decimal UnitPrice { get; set; }

        public override string ToString()
        {
            return OptionName;
        }
    }
}
