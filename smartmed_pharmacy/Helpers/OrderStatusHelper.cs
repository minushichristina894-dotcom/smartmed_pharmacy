using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Helpers
{
    /// <summary>
    /// OOP - Encapsulation: central place for order status badge text and colors.
    /// </summary>
    public static class OrderStatusHelper
    {
        public static string GetStatusBadge(OrderStatus status)
        {
            switch (status)
            {
                case OrderStatus.ReadyForPickup:
                    return "🟢 Ready for Pickup";
                case OrderStatus.Delivered:
                    return "🔵 Delivered";
                case OrderStatus.Processing:
                    return "🟡 Processing";
                default:
                    return "🟡 Pending";
            }
        }

        public static string GetHistoryStatusBadge(OrderStatus status)
        {
            switch (status)
            {
                case OrderStatus.Delivered:
                    return "Delivered 🟢";
                case OrderStatus.ReadyForPickup:
                    return "Ready for Pickup 🟢";
                case OrderStatus.Processing:
                    return "Processing 🟡";
                default:
                    return "Pending 🟡";
            }
        }

        /// <summary>OOP - Abstraction: short status text for admin order list grid.</summary>
        public static string GetAdminListStatus(OrderStatus status)
        {
            switch (status)
            {
                case OrderStatus.Delivered:
                    return "Delivered";
                case OrderStatus.ReadyForPickup:
                    return "Ready";
                case OrderStatus.Processing:
                    return "Processing";
                default:
                    return "Pending";
            }
        }
    }
}
