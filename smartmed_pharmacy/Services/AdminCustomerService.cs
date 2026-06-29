using System;
using System.Collections.Generic;
using System.Linq;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Repositories;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Polymorphism: concrete admin customer service with CRUD on shared customer data.
    /// </summary>
    public class AdminCustomerService : IAdminCustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IOrderHistoryService _orderHistoryService;

        public AdminCustomerService(
            ICustomerRepository customerRepository,
            IOrderHistoryService orderHistoryService)
        {
            _customerRepository = customerRepository;
            _orderHistoryService = orderHistoryService;
        }

        public List<AdminCustomerRow> SearchCustomers(string searchText)
        {
            IEnumerable<Customer> query = _customerRepository.ReadAll();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string term = searchText.Trim();
                query = query.Where(customer =>
                    (customer.FullName != null && customer.FullName.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (customer.Email != null && customer.Email.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (customer.PhoneNumber != null && customer.PhoneNumber.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0));
            }

            return query
                .OrderBy(customer => customer.Id)
                .Select(ToCustomerRow)
                .ToList();
        }

        public AdminCustomerDetail GetCustomerDetail(int customerId)
        {
            Customer customer = _customerRepository.Read(customerId);
            if (customer == null)
            {
                return null;
            }

            return ToCustomerDetail(customer);
        }

        public bool UpdateCustomer(AdminCustomerDetail detail)
        {
            ValidateDetail(detail);

            Customer existing = _customerRepository.Read(detail.CustomerId);
            if (existing == null)
            {
                return false;
            }

            existing.FullName = detail.FullName.Trim();
            existing.Email = detail.Email.Trim();
            existing.PhoneNumber = detail.Phone.Trim();
            existing.Address = detail.Address?.Trim();
            existing.Status = detail.Status;
            return _customerRepository.Update(existing);
        }

        public bool DeleteCustomer(int customerId)
        {
            return _customerRepository.Delete(customerId);
        }

        public List<PharmacyOrder> GetCustomerOrderHistory(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return new List<PharmacyOrder>();
            }

            return _orderHistoryService.GetHistory(username.Trim());
        }

        public List<string> GetStatusOptions()
        {
            return new List<string> { "Active", "Blocked" };
        }

        private static void ValidateDetail(AdminCustomerDetail detail)
        {
            if (detail == null)
            {
                throw new ArgumentNullException(nameof(detail));
            }

            if (detail.CustomerId <= 0)
            {
                throw new ArgumentException("Customer ID is required for update.");
            }

            if (string.IsNullOrWhiteSpace(detail.FullName))
            {
                throw new ArgumentException("Full name is required.");
            }

            if (string.IsNullOrWhiteSpace(detail.Email))
            {
                throw new ArgumentException("Email is required.");
            }

            if (string.IsNullOrWhiteSpace(detail.Phone))
            {
                throw new ArgumentException("Phone number is required.");
            }

            if (string.IsNullOrWhiteSpace(detail.Status))
            {
                throw new ArgumentException("Account status is required.");
            }
        }

        private static AdminCustomerRow ToCustomerRow(Customer customer)
        {
            return new AdminCustomerRow
            {
                Id = customer.Id,
                Name = customer.FullName,
                Email = customer.Email,
                Phone = customer.PhoneNumber,
                Status = CustomerStatusHelper.GetStatusDisplay(customer.Status)
            };
        }

        private static AdminCustomerDetail ToCustomerDetail(Customer customer)
        {
            return new AdminCustomerDetail
            {
                CustomerId = customer.Id,
                FullName = customer.FullName,
                Username = customer.Username,
                Email = customer.Email,
                Phone = customer.PhoneNumber,
                Address = customer.Address,
                Status = string.IsNullOrWhiteSpace(customer.Status) ? "Active" : customer.Status
            };
        }
    }

}
