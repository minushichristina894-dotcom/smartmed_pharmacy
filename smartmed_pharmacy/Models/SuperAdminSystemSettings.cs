namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: system-level settings controlled by Super Admin.
    /// </summary>
    public class SuperAdminSystemSettings
    {
        public bool LowStockNotification { get; set; } = true;

        public string LastBackupFile { get; set; }
    }
}
