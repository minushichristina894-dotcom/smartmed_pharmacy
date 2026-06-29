using System;

namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Abstraction + Inheritance: base document record for pharmacy uploads.
    /// </summary>
    public abstract class PharmacyDocument
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime UploadedDate { get; set; }

        public abstract string DisplaySummary { get; }
    }
}
