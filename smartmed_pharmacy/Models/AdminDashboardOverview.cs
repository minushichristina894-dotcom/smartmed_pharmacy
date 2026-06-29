using System.Collections.Generic;

namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: full admin dashboard data in one overview object.
    /// </summary>
    public class AdminDashboardOverview
    {
        public SalesMetric TotalSales { get; set; }
        public CountMetric MedicineStock { get; set; }
        public CountMetric ActiveOrders { get; set; }
        public CountMetric TotalCustomers { get; set; }
        public List<CategorySalesShare> CategorySales { get; set; } = new List<CategorySalesShare>();
        public List<OrderStatusCount> OrderStatusBreakdown { get; set; } = new List<OrderStatusCount>();
        public List<AdminRecentOrder> RecentOrders { get; set; } = new List<AdminRecentOrder>();
    }
}
