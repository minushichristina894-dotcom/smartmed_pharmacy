using System;
using System.Collections.Generic;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Abstraction: contract for shopping cart operations.
    /// </summary>
    public interface ICartService
    {
        List<CartItem> GetItems(string username);

        void AddItem(string username, MedicineCartEventArgs cartEvent);

        void RemoveItem(string username, Guid itemId);

        void UpdateQuantity(string username, Guid itemId, int quantity);

        OrderSummary GetOrderSummary(string username);

        void Clear(string username);

        void EnsureDemoItems(string username);
    }
}
