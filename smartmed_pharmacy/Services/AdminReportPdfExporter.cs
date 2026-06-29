using System.Collections.Generic;
using System.Text;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Polymorphism: concrete PDF exporter for admin sales, stock, and order reports.
    /// </summary>
    public class AdminReportPdfExporter : IAdminReportExporter
    {
        public void Export(string filePath, AdminReportResult report)
        {
            List<string> lines = BuildReportLines(report);
            string title = report?.Header?.ReportType ?? "Admin Report";
            SimplePdfWriter.Write(filePath, "SMARTMED PHARMACY - " + title.ToUpperInvariant(), lines);
        }

        private static List<string> BuildReportLines(AdminReportResult report)
        {
            List<string> lines = new List<string>();

            if (report == null || report.Header == null)
            {
                lines.Add("No report data available.");
                return lines;
            }

            lines.Add("Report Type: " + report.Header.ReportType);
            lines.Add("Generated: " + report.Header.Date.ToString("dd/MM/yyyy HH:mm"));
            lines.Add(string.Empty);
            lines.Add("SUMMARY");
            lines.Add(report.Summary.Card1Title + ": " + report.Summary.Card1Value);
            lines.Add(report.Summary.Card2Title + ": " + report.Summary.Card2Value);
            lines.Add(report.Summary.Card3Title + ": " + report.Summary.Card3Value);
            lines.Add(report.Summary.Card4Title + ": " + report.Summary.Card4Value);

            if (!string.IsNullOrWhiteSpace(report.Summary.ExtraInfo))
            {
                lines.Add(report.Summary.ExtraInfo);
            }

            lines.Add(string.Empty);
            lines.Add(report.TableTitle.ToUpperInvariant());

            if (report.SalesRows.Count > 0)
            {
                foreach (SalesReportRow row in report.SalesRows)
                {
                    lines.Add(
                        row.DisplayDate + " | " + row.Medicine + " | Qty: " + row.Quantity +
                        " | " + row.DisplayAmount);
                }
            }
            else if (report.StockRows.Count > 0)
            {
                foreach (StockReportRow row in report.StockRows)
                {
                    lines.Add(
                        row.MedicineName + " | Stock: " + row.CurrentStock +
                        " | " + row.StockStatus + " | Exp: " + row.ExpiryDate);
                }
            }
            else if (report.CustomerOrderRows.Count > 0)
            {
                foreach (CustomerOrderReportRow row in report.CustomerOrderRows)
                {
                    lines.Add(
                        row.CustomerName + " | #" + row.OrderID + " | " + row.Medicines +
                        " | " + row.DisplayAmount + " | " + row.OrderStatus);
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
