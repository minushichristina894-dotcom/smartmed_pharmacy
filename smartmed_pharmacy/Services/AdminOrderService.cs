using System;
using System.Collections.Generic;
using System.Linq;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Repositories;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Polymorphism: concrete admin order service for search, view, and status updates.
    /// </summary>
    public class AdminOrderService : IAdminOrderService
    {
        private readonly IOrderService _orderService;
        private readonly ICustomerRepository _customerRepository;

        public AdminOrderService(IOrderService orderService, ICustomerRepository customerRepository)
        {
            _orderService = orderService;
            _customerRepository = customerRepository;
        }

        public List<AdminOrderRow> SearchOrders(string searchText, string statusFilter)
        {
            _orderService.EnsureDemoOrder("customer");
            _orderService.EnsureDemoAdminOrders();

            IEnumerable<PharmacyOrder> query = _orderService.GetAllOrders();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string term = searchText.Trim().Replace("#", string.Empty);
                query = query.Where(order =>
                    order.OrderId.ToString().IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    ResolveCustomerName(order.Username).IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            if (!string.IsNullOrWhiteSpace(statusFilter) && !string.Equals(statusFilter, "All", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(order => MatchesStatusFilter(order.Status, statusFilter));
            }

            return query
                .OrderByDescending(order => order.OrderDate)
                .Select(ToOrderRow)
                .ToList();
        }

        public AdminOrderDetail GetOrderDetail(int orderId)
        {
            PharmacyOrder order = _orderService.GetOrder(orderId);
            if (order == null)
            {
                return null;
            }

            return ToOrderDetail(order);
        }

        public bool UpdateOrderStatus(int orderId, OrderStatus status)
        {
            return _orderService.UpdateOrderStatus(orderId, status);
        }

        public List<string> GetStatusFilterOptions()
        {
            return new List<string> { "All", "Pending", "Ready for Pickup", "Delivered" };
        }

        public List<string> GetOrderStatusOptions()
        {
            return new List<string> { "Pending", "Ready for Pickup", "Delivered" };
        }

        private static bool MatchesStatusFilter(OrderStatus status, string filter)
        {
            if (string.Equals(filter, "Pending", StringComparison.OrdinalIgnoreCase))
            {
                return status == OrderStatus.Pending || status == OrderStatus.Processing;
            }

            if (string.Equals(filter, "Ready for Pickup", StringComparison.OrdinalIgnoreCase))
            {
                return status == OrderStatus.ReadyForPickup;
            }

            if (string.Equals(filter, "Delivered", StringComparison.OrdinalIgnoreCase))
            {
                return status == OrderStatus.Delivered;
            }

            return true;
        }

        public static OrderStatus ParseStatusOption(string statusText)
        {
            if (string.Equals(statusText, "Ready for Pickup", StringComparison.OrdinalIgnoreCase))
            {
                return OrderStatus.ReadyForPickup;
            }

            if (string.Equals(statusText, "Delivered", StringComparison.OrdinalIgnoreCase))
            {
                return OrderStatus.Delivered;
            }

            return OrderStatus.Pending;
        }

        private AdminOrderRow ToOrderRow(PharmacyOrder order)
        {
            return new AdminOrderRow
            {
                Id = order.OrderId,
                Customer = ResolveCustomerName(order.Username),
                Amount = order.FinalTotal,
                Status = OrderStatusHelper.GetAdminListStatus(order.Status),
                Date = order.OrderDate.ToString("dd/MM")
            };
        }

        private AdminOrderDetail ToOrderDetail(PharmacyOrder order)
        {
            return new AdminOrderDetail
            {
                OrderID = order.OrderId,
                OrderDate = order.OrderDate,
                TotalAmount = order.FinalTotal,
                Status = OrderStatusHelper.GetAdminListStatus(order.Status),
                CustomerName = ResolveCustomerName(order.Username, fullName: true),
                Medicines = BuildMedicineList(order),
                PaymentStatus = GetPaymentStatus(order),
                OrderStatusValue = order.Status
            };
        }

        private static string BuildMedicineList(PharmacyOrder order)
        {
            if (order.Details == null || order.Details.Count == 0)
            {
                return "No medicines listed.";
            }

            return string.Join(
                Environment.NewLine,
                order.Details.Select(detail => detail.MedicineName + "       x" + detail.Quantity));
        }

        private static string GetPaymentStatus(PharmacyOrder order)
        {
            if (order.Status == OrderStatus.Delivered)
            {
                return "Paid";
            }

            return "Pending";
        }

        private string ResolveCustomerName(string username, bool fullName = false)
        {
            Customer customer = _customerRepository.ReadByUsername(username);
            if (customer != null && !string.IsNullOrWhiteSpace(customer.FullName))
            {
                if (fullName)
                {
                    return customer.FullName;
                }

                string[] parts = customer.FullName.Split(' ');
                return parts.Length > 0 ? parts[0] : customer.FullName;
            }

            return username;
        }
    }

}
