using System;
using System.Collections.Generic;
using System.Linq;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Repositories;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Polymorphism: concrete super-admin dashboard service for system-wide stats.
    /// </summary>
    public class SuperAdminDashboardService : ISuperAdminDashboardService
    {
        private readonly IAdminRepository _adminRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IOrderService _orderService;
        private readonly IAdminMedicineStockService _medicineStockService;

        public SuperAdminDashboardService(
            IAdminRepository adminRepository,
            ICustomerRepository customerRepository,
            IOrderService orderService,
            IAdminMedicineStockService medicineStockService)
        {
            _adminRepository = adminRepository;
            _customerRepository = customerRepository;
            _orderService = orderService;
            _medicineStockService = medicineStockService;
        }

        public SuperAdminOverview GetOverview()
        {
            _orderService.EnsureDemoOrder("customer");
            _orderService.EnsureDemoAdminOrders();

            int adminCount = _adminRepository.ReadAll().Count;
            int customerCount = _customerRepository.ReadAll().Count;
            int medicineCount = _medicineStockService.SearchStock(string.Empty).Count;
            int orderCount = _orderService.GetAllOrders().Count;

            return new SuperAdminOverview
            {
                TotalAdmins = new CountMetric { Title = "Total Admins", Count = adminCount },
                TotalCustomers = new CountMetric { Title = "Total Customers", Count = customerCount },
                TotalMedicines = new CountMetric { Title = "Total Medicines", Count = medicineCount },
                TotalOrders = new CountMetric { Title = "Total Orders", Count = orderCount },
                MonthlySales = BuildMonthlySales(),
                RecentActivities = BuildRecentActivities(orderCount, customerCount)
            };
        }

        public string GetSuperAdminDisplayName(string username)
        {
            Admin admin = _adminRepository.ReadByUsername(username);
            if (admin != null && !string.IsNullOrWhiteSpace(admin.Name))
            {
                return admin.Name;
            }

            return "Superior Admin";
        }

        private static List<MonthlySalesPoint> BuildMonthlySales()
        {
            return new List<MonthlySalesPoint>
            {
                new MonthlySalesPoint { Month = "January", Amount = 180000m },
                new MonthlySalesPoint { Month = "February", Amount = 210000m },
                new MonthlySalesPoint { Month = "March", Amount = 195000m },
                new MonthlySalesPoint { Month = "April", Amount = 240000m },
                new MonthlySalesPoint { Month = "May", Amount = 265000m },
                new MonthlySalesPoint { Month = "June", Amount = 250000m }
            };
        }

        private static List<SystemActivity> BuildRecentActivities(int orderCount, int customerCount)
        {
            List<SystemActivity> activities = new List<SystemActivity>
            {
                new SystemActivity
                {
                    Message = "Admin added medicine",
                    Category = "Admin Action"
                },
                new SystemActivity
                {
                    Message = "Order status updated",
                    Category = "System Update"
                },
                new SystemActivity
                {
                    Message = "New customer registered",
                    Category = "Customer Activity"
                }
            };

            if (orderCount > 0)
            {
                activities.Add(new SystemActivity
                {
                    Message = orderCount + " orders tracked in the system",
                    Category = "System Update"
                });
            }

            if (customerCount > 0)
            {
                activities.Add(new SystemActivity
                {
                    Message = customerCount + " customers registered overall",
                    Category = "Customer Activity"
                });
            }

            return activities.Take(5).ToList();
        }
    }
}
