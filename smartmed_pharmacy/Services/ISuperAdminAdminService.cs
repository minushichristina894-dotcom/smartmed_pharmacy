using System.Collections.Generic;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Abstraction: contract for super-admin admin account CRUD.
    /// </summary>
    public interface ISuperAdminAdminService
    {
        List<AdminManageRow> SearchAdmins(string searchText);

        AdminManageDetail GetAdminDetail(int adminId);

        int CreateAdmin(AdminManageDetail detail);

        void UpdateAdmin(AdminManageDetail detail);

        void DeleteAdmin(int adminId, string loggedInSuperAdminUsername);

        List<string> GetRoleOptions();

        List<string> GetStatusOptions();
    }
}
