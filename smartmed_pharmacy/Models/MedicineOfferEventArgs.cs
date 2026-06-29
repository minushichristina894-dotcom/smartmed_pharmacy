using System;

namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: carries selected medicine name from offer card to form.
    /// </summary>
    public class MedicineOfferEventArgs : EventArgs
    {
        public string MedicineName { get; }

        public MedicineOfferEventArgs(string medicineName)
        {
            MedicineName = medicineName;
        }
    }
}
