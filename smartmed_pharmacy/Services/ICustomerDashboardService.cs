using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Abstraction: defines dashboard operations without showing implementation details.
    /// </summary>
    public interface ICustomerDashboardService
    {
        DashboardOverview GetOverview(string username);

        string GetCustomerDisplayName(string username);
    }
}
