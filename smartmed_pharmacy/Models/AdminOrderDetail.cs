namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Inheritance: admin order detail extends OrderBase with customer and medicine info.
    /// </summary>
    public class AdminOrderDetail : OrderBase
    {
        public string CustomerName { get; set; }
        public string Medicines { get; set; }
        public string PaymentStatus { get; set; }
        public OrderStatus OrderStatusValue { get; set; }
    }

}
