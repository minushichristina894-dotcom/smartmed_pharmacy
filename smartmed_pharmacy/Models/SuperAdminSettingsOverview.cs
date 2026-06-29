namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Inheritance: super-admin settings extend admin overview with system controls.
    /// </summary>
    public class SuperAdminSettingsOverview : AdminSettingsOverview
    {
        public SuperAdminSystemSettings SystemSettings { get; set; }
    }
}
