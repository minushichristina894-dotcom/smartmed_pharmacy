using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Abstraction: contract for super-admin system overview data.
    /// </summary>
    public interface ISuperAdminDashboardService
    {
        SuperAdminOverview GetOverview();

        string GetSuperAdminDisplayName(string username);
    }
}
