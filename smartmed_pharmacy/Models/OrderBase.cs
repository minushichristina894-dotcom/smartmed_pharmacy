using System;

namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Abstraction + Inheritance: base order fields shared by admin order views.
    /// Assignment Order class: OrderID, OrderDate, TotalAmount, Status.
    /// </summary>
    public abstract class OrderBase
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
    }

}
