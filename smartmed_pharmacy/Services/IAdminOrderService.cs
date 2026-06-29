using System.Collections.Generic;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Abstraction: contract for admin order management operations.
    /// </summary>
    public interface IAdminOrderService
    {
        List<AdminOrderRow> SearchOrders(string searchText, string statusFilter);

        AdminOrderDetail GetOrderDetail(int orderId);

        bool UpdateOrderStatus(int orderId, OrderStatus status);

        List<string> GetStatusFilterOptions();

        List<string> GetOrderStatusOptions();
    }

}
