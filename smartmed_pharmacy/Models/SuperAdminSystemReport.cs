using System;

namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Inheritance: system report header extends base Report with date range.
    /// </summary>
    public class SuperAdminSystemReport : Report
    {
        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }

        public string Scope { get; set; } = "Whole System";
    }
}
