using System;
using System.Collections.Generic;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Abstraction: contract for super-admin system report generation and export.
    /// </summary>
    public interface ISuperAdminReportService
    {
        List<string> GetReportTypes();

        SuperAdminReportResult GenerateReport(string reportType, DateTime fromDate, DateTime toDate);

        void ExportReportPdf(string filePath, SuperAdminReportResult report);
    }
}
