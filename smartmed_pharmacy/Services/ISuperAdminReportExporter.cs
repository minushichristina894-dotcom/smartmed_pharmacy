using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Abstraction: contract for exporting super-admin system reports to PDF.
    /// </summary>
    public interface ISuperAdminReportExporter
    {
        void Export(string filePath, SuperAdminReportResult report);
    }
}
