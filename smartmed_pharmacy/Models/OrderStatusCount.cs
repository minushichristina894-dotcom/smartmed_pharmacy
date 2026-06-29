using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: one order status count for admin dashboard.
    /// </summary>
    public class OrderStatusCount
    {
        public OrderStatus Status { get; set; }
        public string Label { get; set; }
        public int Count { get; set; }
        public string Badge { get; set; }
    }
}
