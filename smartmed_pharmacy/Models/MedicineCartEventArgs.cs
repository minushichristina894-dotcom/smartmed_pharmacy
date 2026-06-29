using System;

namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: carries cart action data from a medicine card to the form.
    /// </summary>
    public class MedicineCartEventArgs : EventArgs
    {
        public MedicineItem Medicine { get; }
        public MedicinePriceOption PriceOption { get; }
        public int Quantity { get; }
        public decimal TotalPrice { get; }

        public MedicineCartEventArgs(MedicineItem medicine, MedicinePriceOption priceOption, int quantity)
        {
            Medicine = medicine;
            PriceOption = priceOption;
            Quantity = quantity;
            TotalPrice = priceOption.UnitPrice * quantity;
        }
    }
}
