namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: keeps dashboard summary data in one object.
    /// </summary>
    public class DashboardOverview
    {
        public int CartItems { get; set; }
        public int ActiveOrders { get; set; }
        public int MedicinesAvailable { get; set; }

        public DashboardOverview(int cartItems, int activeOrders, int medicinesAvailable)
        {
            CartItems = cartItems;
            ActiveOrders = activeOrders;
            MedicinesAvailable = medicinesAvailable;
        }
    }
}
