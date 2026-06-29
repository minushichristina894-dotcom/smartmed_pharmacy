using System;
using System.Collections.Generic;
using System.Linq;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Repositories;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Polymorphism: concrete admin dashboard service that aggregates pharmacy data.
    /// </summary>
    public class AdminDashboardService : IAdminDashboardService
    {
        private readonly IOrderService _orderService;
        private readonly IMedicineStoreService _medicineStoreService;
        private readonly ICustomerRepository _customerRepository;

        public AdminDashboardService(
            IOrderService orderService,
            IMedicineStoreService medicineStoreService,
            ICustomerRepository customerRepository)
        {
            _orderService = orderService;
            _medicineStoreService = medicineStoreService;
            _customerRepository = customerRepository;
        }

        public AdminDashboardOverview GetOverview()
        {
            _orderService.EnsureDemoOrder("customer");
            _orderService.EnsureDemoAdminOrders();

            List<PharmacyOrder> allOrders = _orderService.GetAllOrders();

            return new AdminDashboardOverview
            {
                TotalSales = new SalesMetric
                {
                    Title = "Total Sales",
                    Amount = 1250000m
                },
                MedicineStock = new CountMetric
                {
                    Title = "Medicines Stock",
                    Count = _medicineStoreService.GetTotalStock()
                },
                ActiveOrders = new CountMetric
                {
                    Title = "Active Orders",
                    Count = 75
                },
                TotalCustomers = new CountMetric
                {
                    Title = "Customers",
                    Count = Math.Max(1200, _customerRepository.ReadAll().Count)
                },
                CategorySales = GetCategorySales(),
                OrderStatusBreakdown = GetOrderStatusBreakdown(),
                RecentOrders = BuildRecentOrders(allOrders)
            };
        }

        public string GetAdminDisplayName(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return "Admin";
            }

            Admin admin = PharmacyDataStore.AdminRepository.ReadByUsername(username);
            if (admin != null && !string.IsNullOrWhiteSpace(admin.Name))
            {
                return admin.Name;
            }

            if (username.Equals("superadmin", StringComparison.OrdinalIgnoreCase))
            {
                return "Super Admin";
            }

            return "Admin";
        }

        private static List<CategorySalesShare> GetCategorySales()
        {
            return new List<CategorySalesShare>
            {
                new CategorySalesShare { Category = "Pain Relief", Percentage = 40m },
                new CategorySalesShare { Category = "Vitamins", Percentage = 25m },
                new CategorySalesShare { Category = "Syrups", Percentage = 15m },
                new CategorySalesShare { Category = "Others", Percentage = 20m }
            };
        }

        private static List<OrderStatusCount> GetOrderStatusBreakdown()
        {
            return new List<OrderStatusCount>
            {
                new OrderStatusCount
                {
                    Status = OrderStatus.Pending,
                    Label = "Pending",
                    Count = 20,
                    Badge = "🟡"
                },
                new OrderStatusCount
                {
                    Status = OrderStatus.ReadyForPickup,
                    Label = "Ready Pickup",
                    Count = 30,
                    Badge = "🔵"
                },
                new OrderStatusCount
                {
                    Status = OrderStatus.Delivered,
                    Label = "Delivered",
                    Count = 25,
                    Badge = "🟢"
                }
            };
        }

        private List<AdminRecentOrder> BuildRecentOrders(List<PharmacyOrder> allOrders)
        {
            if (allOrders.Count > 0)
            {
                return allOrders
                    .OrderByDescending(order => order.OrderDate)
                    .Take(5)
                    .Select(order => new AdminRecentOrder
                    {
                        OrderId = order.OrderId,
                        CustomerName = ResolveCustomerName(order.Username),
                        Amount = order.FinalTotal,
                        StatusLabel = OrderStatusHelper.GetHistoryStatusBadge(order.Status)
                    })
                    .ToList();
            }

            return new List<AdminRecentOrder>
            {
                new AdminRecentOrder
                {
                    OrderId = 1001,
                    CustomerName = "John",
                    Amount = 480m,
                    StatusLabel = "Delivered 🟢"
                },
                new AdminRecentOrder
                {
                    OrderId = 1002,
                    CustomerName = "Sara",
                    Amount = 700m,
                    StatusLabel = "Pending 🟡"
                }
            };
        }

        private string ResolveCustomerName(string username)
        {
            Customer customer = _customerRepository.ReadByUsername(username);
            if (customer != null && !string.IsNullOrWhiteSpace(customer.FullName))
            {
                string[] parts = customer.FullName.Split(' ');
                return parts.Length > 0 ? parts[0] : customer.FullName;
            }

            return username;
        }
    }
}
