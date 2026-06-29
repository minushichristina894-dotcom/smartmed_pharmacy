namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Inheritance: currency metric for Total Sales card.
    /// </summary>
    public class SalesMetric : DashboardMetric
    {
        public decimal Amount { get; set; }

        public override string DisplayValue
        {
            get { return "Rs." + Amount.ToString("N0"); }
        }
    }
}
