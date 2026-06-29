using System.Collections.Generic;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Abstraction: contract for placing and tracking orders.
    /// </summary>
    public interface IOrderService
    {
        PharmacyOrder PlaceOrder(string username, string paymentMethod);

        int GetOrderCount(string username);

        List<PharmacyOrder> GetOrders(string username);

        List<PharmacyOrder> GetAllOrders();

        List<PharmacyOrder> SearchOrders(string username, string searchText);

        PharmacyOrder GetOrder(int orderId);

        void EnsureDemoOrder(string username);

        void EnsureDemoAdminOrders();

        bool UpdateOrderStatus(int orderId, OrderStatus status);
    }
}
