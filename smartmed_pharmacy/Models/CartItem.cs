using System;

namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: one line item inside the customer shopping cart.
    /// </summary>
    public class CartItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string MedicineName { get; set; }
        public string BuyType { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public decimal LineTotal
        {
            get { return UnitPrice * Quantity; }
        }

        public string DisplayImage
        {
            get { return "💊"; }
        }

        public string DisplayPrice
        {
            get { return "Rs." + LineTotal.ToString("0.##"); }
        }
    }
}
