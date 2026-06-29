using System;
using System.Collections.Generic;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Abstraction: contract for admin report generation and PDF export.
    /// </summary>
    public interface IAdminReportService
    {
        List<string> GetReportTypes();

        AdminReportResult GenerateReport(string reportType, DateTime fromDate, DateTime toDate);

        void ExportReportPdf(string filePath, AdminReportResult report);
    }
}
