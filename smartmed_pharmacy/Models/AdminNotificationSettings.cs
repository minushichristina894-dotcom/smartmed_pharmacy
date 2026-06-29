namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: notification toggle values for admin alerts.
    /// </summary>
    public class AdminNotificationSettings
    {
        public bool LowStockAlert { get; set; } = true;

        public bool OrderNotification { get; set; } = true;

        public bool ExpiryAlert { get; set; } = true;
    }
}
