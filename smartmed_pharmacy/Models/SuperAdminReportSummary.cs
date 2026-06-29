namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Inheritance: super-admin summary reuses admin card layout with system scope.
    /// </summary>
    public class SuperAdminReportSummary : AdminReportSummary
    {
        public string ReportScope { get; set; } = "Whole System Overview";
    }
}
