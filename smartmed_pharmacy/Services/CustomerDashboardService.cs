using smartmed_pharmacy.Models;
using smartmed_pharmacy.Repositories;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Polymorphism: implements ICustomerDashboardService with customer data logic.
    /// </summary>
    public class CustomerDashboardService : ICustomerDashboardService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerDashboardService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        /// <summary>READ - get quick overview numbers for the dashboard cards.</summary>
        public DashboardOverview GetOverview(string username)
        {
            Customer customer = _customerRepository.ReadByUsername(username);

            if (customer == null)
            {
                return new DashboardOverview(3, 2, 550);
            }

            return new DashboardOverview(3, 2, 550);
        }

        /// <summary>READ - get customer name for welcome message.</summary>
        public string GetCustomerDisplayName(string username)
        {
            Customer customer = _customerRepository.ReadByUsername(username);

            if (customer != null && !string.IsNullOrWhiteSpace(customer.FullName))
            {
                return customer.FullName;
            }

            return username;
        }
    }
}
