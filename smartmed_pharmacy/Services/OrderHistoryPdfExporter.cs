using System.Collections.Generic;
using System.Text;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Polymorphism: concrete PDF exporter for customer order history.
    /// </summary>
    public class OrderHistoryPdfExporter : IOrderHistoryReportExporter
    {
        public void Export(string filePath, string customerName, List<PharmacyOrder> orders)
        {
            List<string> lines = BuildReportLines(customerName, orders);
            SimplePdfWriter.Write(filePath, "SMARTMED PHARMACY", lines);
        }

        private static List<string> BuildReportLines(string customerName, List<PharmacyOrder> orders)
        {
            List<string> lines = new List<string>
            {
                "Customer Order History",
                "Customer Name: " + customerName,
                string.Empty
            };

            if (orders == null || orders.Count == 0)
            {
                lines.Add("No orders found.");
                return lines;
            }

            foreach (PharmacyOrder order in orders)
            {
                lines.Add("Order ID: " + order.DisplayOrderId);
                lines.Add("Date: " + order.FormattedDate);
                lines.Add("Status: " + OrderStatusHelper.GetHistoryStatusBadge(order.Status));
                lines.Add("Medicine List:");

                foreach (OrderDetail item in order.Details)
                {
                    lines.Add(
                        "- " + item.MedicineName +
                        " | Qty: " + item.Quantity +
                        " | Price: Rs." + item.LineTotal.ToString("0.##"));
                }

                lines.Add("Total Amount: " + order.DisplayTotal);
                lines.Add(string.Empty);
            }

            return lines;
        }
    }
}
