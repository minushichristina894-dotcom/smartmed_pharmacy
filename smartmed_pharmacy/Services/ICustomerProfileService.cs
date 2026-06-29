using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Abstraction: contract for customer profile read and update operations.
    /// </summary>
    public interface ICustomerProfileService
    {
        Customer GetProfile(string username);

        bool UpdateProfile(Customer customer);

        string SaveProfileImage(string sourceImagePath, int customerId);
    }
}
