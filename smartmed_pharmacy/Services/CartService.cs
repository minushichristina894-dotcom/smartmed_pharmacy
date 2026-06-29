using System;
using System.Collections.Generic;
using System.Linq;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Repositories;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Polymorphism: concrete cart service backed by SQL Server.
    /// </summary>
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;

        public CartService(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        public CartService()
            : this(new CartRepository())
        {
        }

        public List<CartItem> GetItems(string username)
        {
            return _cartRepository.GetItems(username);
        }

        public void AddItem(string username, MedicineCartEventArgs cartEvent)
        {
            if (cartEvent == null || cartEvent.Medicine == null || cartEvent.PriceOption == null)
            {
                return;
            }

            _cartRepository.AddOrUpdateItem(username, new CartItem
            {
                MedicineName = cartEvent.Medicine.Name,
                BuyType = cartEvent.PriceOption.OptionName,
                Quantity = cartEvent.Quantity,
                UnitPrice = cartEvent.PriceOption.UnitPrice
            });
        }

        public void RemoveItem(string username, Guid itemId)
        {
            _cartRepository.RemoveItem(username, itemId);
        }

        public void UpdateQuantity(string username, Guid itemId, int quantity)
        {
            if (quantity < 1)
            {
                quantity = 1;
            }

            _cartRepository.UpdateQuantity(username, itemId, quantity);
        }

        public OrderSummary GetOrderSummary(string username)
        {
            List<CartItem> items = GetItems(username);
            int totalItems = items.Sum(item => item.Quantity);
            decimal subTotal = items.Sum(item => item.LineTotal);
            decimal discount = CalculateDiscount(items);

            return new OrderSummary
            {
                TotalItems = totalItems,
                SubTotal = subTotal,
                Discount = discount,
                FinalTotal = subTotal - discount
            };
        }

        public void Clear(string username)
        {
            _cartRepository.Clear(username);
        }

        public void EnsureDemoItems(string username)
        {
            List<CartItem> items = GetItems(username);

            if (items.Count > 0)
            {
                return;
            }

            _cartRepository.AddOrUpdateItem(username, new CartItem
            {
                MedicineName = "PANADOL",
                BuyType = "Loose",
                Quantity = 3,
                UnitPrice = 10m
            });

            _cartRepository.AddOrUpdateItem(username, new CartItem
            {
                MedicineName = "VITAMIN C",
                BuyType = "Pack",
                Quantity = 1,
                UnitPrice = 500m
            });
        }

        private static decimal CalculateDiscount(List<CartItem> items)
        {
            decimal discount = 0m;

            foreach (CartItem item in items)
            {
                if (item.MedicineName.Equals("PANADOL", StringComparison.OrdinalIgnoreCase))
                {
                    discount += item.LineTotal * 0.10m;
                }

                if (item.MedicineName.Equals("VITAMIN C", StringComparison.OrdinalIgnoreCase))
                {
                    discount += item.LineTotal * 0.20m;
                }
            }

            if (discount > 50m)
            {
                discount = 50m;
            }

            return Math.Round(discount, 2);
        }
    }
}
