using System.Collections.Generic;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Repositories
{
    /// <summary>
    /// OOP - Abstraction: contract for admin account data access with full CRUD.
    /// </summary>
    public interface IAdminRepository
    {
        Admin ReadById(int adminId);

        Admin ReadByUsername(string username);

        List<Admin> ReadAll();

        Admin Create(Admin admin);

        bool Update(Admin admin);

        bool Delete(int adminId);

        bool ValidatePassword(string username, string password);
    }
}
