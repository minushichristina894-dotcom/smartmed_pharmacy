namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: bundles all settings data loaded into the form.
    /// </summary>
    public class AdminSettingsOverview
    {
        public Admin Profile { get; set; }

        public AdminNotificationSettings Notifications { get; set; }

        public PharmacyInfo Pharmacy { get; set; }
    }
}
