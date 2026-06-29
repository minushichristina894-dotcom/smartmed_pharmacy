namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Inheritance: count metric for stock, orders, and customers cards.
    /// </summary>
    public class CountMetric : DashboardMetric
    {
        public int Count { get; set; }

        public override string DisplayValue
        {
            get { return Count.ToString("N0"); }
        }
    }
}
