using System.Collections.Generic;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Abstraction: contract for exporting order history reports.
    /// </summary>
    public interface IOrderHistoryReportExporter
    {
        void Export(string filePath, string customerName, List<PharmacyOrder> orders);
    }
}
