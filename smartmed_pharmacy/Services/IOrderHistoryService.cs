using System.Collections.Generic;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Abstraction: contract for order history search and export.
    /// </summary>
    public interface IOrderHistoryService
    {
        List<PharmacyOrder> GetHistory(string username);

        List<PharmacyOrder> SearchHistory(string username, string searchText);

        string GetCustomerName(string username);

        void ExportHistoryPdf(string username, string filePath);
    }
}
