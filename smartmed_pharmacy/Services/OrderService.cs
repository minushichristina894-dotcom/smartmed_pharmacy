using System;
using System.Collections.Generic;
using System.Linq;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Repositories;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Polymorphism: concrete order service backed by SQL Server.
    /// </summary>
    public class OrderService : IOrderService
    {
        private readonly ICartService _cartService;
        private readonly IMedicineStoreService _medicineStoreService;
        private readonly ICustomerRepository _customerRepository;
        private readonly IOrderRepository _orderRepository;

        public OrderService(
            ICartService cartService,
            IMedicineStoreService medicineStoreService,
            ICustomerRepository customerRepository,
            IOrderRepository orderRepository)
        {
            _cartService = cartService;
            _medicineStoreService = medicineStoreService;
            _customerRepository = customerRepository;
            _orderRepository = orderRepository;
        }

        public PharmacyOrder PlaceOrder(string username, string paymentMethod)
        {
            List<CartItem> items = _cartService.GetItems(username);

            if (items.Count == 0)
            {
                throw new InvalidOperationException("Your cart is empty. Add medicines before placing an order.");
            }

            Customer customer = _customerRepository.ReadByUsername(username);
            if (customer == null)
            {
                throw new InvalidOperationException("Customer profile not found. Please register first.");
            }

            OrderSummary summary = _cartService.GetOrderSummary(username);

            PharmacyOrder order = new PharmacyOrder
            {
                Username = username,
                OrderDate = DateTime.Now,
                PaymentMethod = paymentMethod,
                SubTotal = summary.SubTotal,
                Discount = summary.Discount,
                FinalTotal = summary.FinalTotal,
                Status = OrderStatus.Pending,
                Details = items.Select(item => new OrderDetail
                {
                    Id = item.Id,
                    MedicineName = item.MedicineName,
                    BuyType = item.BuyType,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                }).ToList()
            };

            foreach (CartItem item in items)
            {
                _medicineStoreService.ReduceStock(item.MedicineName, item.Quantity);
            }

            _orderRepository.Create(order);
            _cartService.Clear(username);
            return order;
        }

        public int GetOrderCount(string username)
        {
            return _orderRepository.GetByUsername(username).Count;
        }

        public List<PharmacyOrder> GetOrders(string username)
        {
            return _orderRepository.GetByUsername(username)
                .OrderByDescending(order => order.OrderDate)
                .ToList();
        }

        public List<PharmacyOrder> GetAllOrders()
        {
            return _orderRepository.GetAll();
        }

        public List<PharmacyOrder> SearchOrders(string username, string searchText)
        {
            List<PharmacyOrder> orders = GetOrders(username);

            if (string.IsNullOrWhiteSpace(searchText))
            {
                return orders;
            }

            string term = searchText.Trim().Replace("#", string.Empty);

            return orders
                .Where(order =>
                    order.OrderId.ToString().IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    order.MedicineSummary.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
        }

        public PharmacyOrder GetOrder(int orderId)
        {
            return _orderRepository.GetById(orderId);
        }

        public void EnsureDemoOrder(string username)
        {
            if (GetOrders(username).Count > 0)
            {
                return;
            }

            _orderRepository.Create(new PharmacyOrder
            {
                Username = username,
                OrderDate = new DateTime(2026, 6, 10),
                PaymentMethod = "Cash On Delivery",
                SubTotal = 530m,
                Discount = 50m,
                FinalTotal = 480m,
                Status = OrderStatus.Pending,
                Details = new List<OrderDetail>
                {
                    new OrderDetail
                    {
                        MedicineName = "PANADOL",
                        BuyType = "Loose",
                        Quantity = 3,
                        UnitPrice = 10m
                    },
                    new OrderDetail
                    {
                        MedicineName = "VITAMIN C",
                        BuyType = "Pack",
                        Quantity = 1,
                        UnitPrice = 500m
                    }
                }
            });
        }

        public void EnsureDemoAdminOrders()
        {
            if (!GetOrders("sara").Any(order => order.Status == OrderStatus.ReadyForPickup))
            {
                _orderRepository.Create(new PharmacyOrder
                {
                    Username = "sara",
                    OrderDate = new DateTime(2026, 6, 11),
                    PaymentMethod = "Card",
                    SubTotal = 700m,
                    Discount = 0m,
                    FinalTotal = 700m,
                    Status = OrderStatus.ReadyForPickup,
                    Details = new List<OrderDetail>
                    {
                        new OrderDetail
                        {
                            MedicineName = "PARACETAMOL",
                            BuyType = "Strip",
                            Quantity = 2,
                            UnitPrice = 110m
                        },
                        new OrderDetail
                        {
                            MedicineName = "SYRUP",
                            BuyType = "Bottle",
                            Quantity = 2,
                            UnitPrice = 250m
                        }
                    }
                });
            }

            if (!GetOrders("mike").Any(order => order.Status == OrderStatus.Delivered))
            {
                _orderRepository.Create(new PharmacyOrder
                {
                    Username = "mike",
                    OrderDate = new DateTime(2026, 6, 12),
                    PaymentMethod = "Cash On Delivery",
                    SubTotal = 300m,
                    Discount = 0m,
                    FinalTotal = 300m,
                    Status = OrderStatus.Delivered,
                    Details = new List<OrderDetail>
                    {
                        new OrderDetail
                        {
                            MedicineName = "SYRUP",
                            BuyType = "Bottle",
                            Quantity = 1,
                            UnitPrice = 250m
                        },
                        new OrderDetail
                        {
                            MedicineName = "PANADOL",
                            BuyType = "Loose",
                            Quantity = 5,
                            UnitPrice = 10m
                        }
                    }
                });
            }
        }

        public bool UpdateOrderStatus(int orderId, OrderStatus status)
        {
            return _orderRepository.UpdateStatus(orderId, status);
        }
    }
}
