using System.Collections.Generic;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Abstraction: contract for exporting admin reports to PDF.
    /// </summary>
    public interface IAdminReportExporter
    {
        void Export(string filePath, AdminReportResult report);
    }
}
