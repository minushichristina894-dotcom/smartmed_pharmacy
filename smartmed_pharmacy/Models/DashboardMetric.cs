namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Abstraction: base metric used on admin dashboard cards.
    /// </summary>
    public abstract class DashboardMetric
    {
        public string Title { get; set; }

        public abstract string DisplayValue { get; }
    }
}
