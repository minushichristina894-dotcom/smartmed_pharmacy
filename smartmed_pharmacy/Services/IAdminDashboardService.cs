using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Abstraction: contract for admin dashboard statistics and reports.
    /// </summary>
    public interface IAdminDashboardService
    {
        AdminDashboardOverview GetOverview();

        string GetAdminDisplayName(string username);
    }
}
