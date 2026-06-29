using System.Collections.Generic;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Abstraction: contract for admin customer management operations.
    /// </summary>
    public interface IAdminCustomerService
    {
        List<AdminCustomerRow> SearchCustomers(string searchText);

        AdminCustomerDetail GetCustomerDetail(int customerId);

        bool UpdateCustomer(AdminCustomerDetail detail);

        bool DeleteCustomer(int customerId);

        List<PharmacyOrder> GetCustomerOrderHistory(string username);

        List<string> GetStatusOptions();
    }

}
