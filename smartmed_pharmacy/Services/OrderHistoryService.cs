using System.Collections.Generic;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Repositories;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Polymorphism: concrete order history service using order data and PDF exporter.
    /// </summary>
    public class OrderHistoryService : IOrderHistoryService
    {
        private readonly IOrderService _orderService;
        private readonly ICustomerRepository _customerRepository;
        private readonly IOrderHistoryReportExporter _reportExporter;

        public OrderHistoryService(
            IOrderService orderService,
            ICustomerRepository customerRepository,
            IOrderHistoryReportExporter reportExporter)
        {
            _orderService = orderService;
            _customerRepository = customerRepository;
            _reportExporter = reportExporter;
        }

        public List<PharmacyOrder> GetHistory(string username)
        {
            _orderService.EnsureDemoOrder(username);
            return _orderService.GetOrders(username);
        }

        public List<PharmacyOrder> SearchHistory(string username, string searchText)
        {
            _orderService.EnsureDemoOrder(username);
            return _orderService.SearchOrders(username, searchText);
        }

        public string GetCustomerName(string username)
        {
            Customer customer = _customerRepository.ReadByUsername(username);
            if (customer != null && !string.IsNullOrWhiteSpace(customer.FullName))
            {
                return customer.FullName;
            }

            return username;
        }

        public void ExportHistoryPdf(string username, string filePath)
        {
            List<PharmacyOrder> orders = GetHistory(username);
            string customerName = GetCustomerName(username);
            _reportExporter.Export(filePath, customerName, orders);
        }
    }
}
