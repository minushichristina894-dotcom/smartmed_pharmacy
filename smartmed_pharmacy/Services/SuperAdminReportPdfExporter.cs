using System.Collections.Generic;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Polymorphism: concrete PDF exporter for super-admin system reports.
    /// </summary>
    public class SuperAdminReportPdfExporter : ISuperAdminReportExporter
    {
        public void Export(string filePath, SuperAdminReportResult report)
        {
            List<string> lines = BuildReportLines(report);
            string title = report?.Header?.ReportType ?? "System Report";
            SimplePdfWriter.Write(filePath, "SMARTMED PHARMACY - SUPER ADMIN " + title.ToUpperInvariant(), lines);
        }

        private static List<string> BuildReportLines(SuperAdminReportResult report)
        {
            List<string> lines = new List<string>();

            if (report == null || report.Header == null)
            {
                lines.Add("No report data available.");
                return lines;
            }

            lines.Add("Report Scope: " + report.Header.Scope);
            lines.Add("Report Type: " + report.Header.ReportType);
            lines.Add("Date Range: " + report.Header.FromDate.ToString("dd/MM/yyyy") +
                      " to " + report.Header.ToDate.ToString("dd/MM/yyyy"));
            lines.Add("Generated: " + report.Header.Date.ToString("dd/MM/yyyy HH:mm"));
            lines.Add(string.Empty);
            lines.Add("SYSTEM SUMMARY");
            lines.Add(report.Summary.Card1Title + ": " + report.Summary.Card1Value);
            lines.Add(report.Summary.Card2Title + ": " + report.Summary.Card2Value);
            lines.Add(report.Summary.Card3Title + ": " + report.Summary.Card3Value);
            lines.Add(report.Summary.Card4Title + ": " + report.Summary.Card4Value);

            if (!string.IsNullOrWhiteSpace(report.Summary.ExtraInfo))
            {
                lines.Add(report.Summary.ExtraInfo);
            }

            lines.Add(string.Empty);
            lines.Add((report.DetailTitle ?? "DETAILS").ToUpperInvariant());

            if (report.SalesOverviewRows.Count > 0)
            {
                foreach (SuperAdminSalesOverviewRow row in report.SalesOverviewRows)
                {
                    lines.Add(row.Month + " | Revenue: " + row.DisplayRevenue + " | Orders: " + row.OrderCount);
                }
            }
            else if (report.AdminActivityRows.Count > 0)
            {
                foreach (SuperAdminAdminActivityRow row in report.AdminActivityRows)
                {
                    lines.Add(
                        row.AdminName + " | " + row.Role + " | " + row.DisplayStatus +
                        " | Actions: " + row.ActionsHandled);
                }
            }
            else if (report.OrderSummaryRows.Count > 0)
            {
                foreach (SuperAdminOrderSummaryRow row in report.OrderSummaryRows)
                {
                    lines.Add(
                        row.Period + " | Total: " + row.TotalOrders +
                        " | Completed: " + row.CompletedOrders +
                        " | Pending: " + row.PendingOrders +
                        " | " + row.DisplayRevenue);
                }
            }
            else if (report.CustomerGrowthRows.Count > 0)
            {
                foreach (SuperAdminCustomerGrowthRow row in report.CustomerGrowthRows)
                {
                    lines.Add(
                        row.Month + " | New: " + row.NewCustomers +
                        " | Total: " + row.TotalCustomers +
                        " | Growth: " + row.GrowthRate);
                }
            }
            else
            {
                lines.Add("No records found for the selected date range.");
            }

            return lines;
        }
    }
}
