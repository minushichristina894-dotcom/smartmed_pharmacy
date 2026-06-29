using System.Collections.Generic;

namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: full super-admin dashboard data package.
    /// </summary>
    public class SuperAdminOverview
    {
        public CountMetric TotalAdmins { get; set; }

        public CountMetric TotalCustomers { get; set; }

        public CountMetric TotalMedicines { get; set; }

        public CountMetric TotalOrders { get; set; }

        public List<MonthlySalesPoint> MonthlySales { get; set; } = new List<MonthlySalesPoint>();

        public List<SystemActivity> RecentActivities { get; set; } = new List<SystemActivity>();
    }
}
