namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Abstraction: shared order status values for customer and admin flows.
    /// </summary>
    public enum OrderStatus
    {
        Pending,
        Processing,
        ReadyForPickup,
        Delivered
    }
}
