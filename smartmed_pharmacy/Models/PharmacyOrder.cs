using System;
using System.Collections.Generic;
using System.Linq;

namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: stores one completed pharmacy order.
    /// </summary>
    public class PharmacyOrder
    {
        public int OrderId { get; set; }
        public string Username { get; set; }
        public DateTime OrderDate { get; set; }
        public string PaymentMethod { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Discount { get; set; }
        public decimal FinalTotal { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public List<OrderDetail> Details { get; set; } = new List<OrderDetail>();

        public string DisplayOrderId
        {
            get { return "#" + OrderId; }
        }

        public string FormattedDate
        {
            get { return OrderDate.ToString("dd/MM/yyyy"); }
        }

        public string MedicineSummary
        {
            get
            {
                return string.Join(", ", Details.Select(detail => detail.MedicineName));
            }
        }

        public string MedicineBulletList
        {
            get
            {
                return string.Join(
                    Environment.NewLine,
                    Details.Select(detail => "• " + detail.MedicineName));
            }
        }

        public string DisplayTotal
        {
            get { return "Rs." + FinalTotal.ToString("0.##"); }
        }

        public string StatusBadge
        {
            get { return Helpers.OrderStatusHelper.GetStatusBadge(Status); }
        }
    }

    /// <summary>
    /// OOP - Inheritance: order detail extends cart concept with saved order data.
    /// </summary>
    public class OrderDetail : CartItem
    {
    }
}
