using System.Collections.Generic;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Repositories
{
    /// <summary>
    /// OOP - Interface (Abstraction): defines CRUD contract for customer data.
    /// Any repository class must implement these four operations.
    /// </summary>
    public interface ICustomerRepository
    {
        /// <summary>Create - adds a new customer record.</summary>
        Customer Create(Customer customer);

        /// <summary>Read - gets one customer by ID.</summary>
        Customer Read(int id);

        /// <summary>Read - gets one customer by username.</summary>
        Customer ReadByUsername(string username);

        /// <summary>Read - gets one customer by email.</summary>
        Customer ReadByEmail(string email);

        /// <summary>Read - gets all customer records.</summary>
        List<Customer> ReadAll();

        /// <summary>Update - changes an existing customer record.</summary>
        bool Update(Customer customer);

        /// <summary>Delete - removes a customer record by ID.</summary>
        bool Delete(int id);
    }
}
