using System;

namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: carries selected order from history card to form.
    /// </summary>
    public class OrderHistoryEventArgs : EventArgs
    {
        public PharmacyOrder Order { get; }

        public OrderHistoryEventArgs(PharmacyOrder order)
        {
            Order = order;
        }
    }
}
