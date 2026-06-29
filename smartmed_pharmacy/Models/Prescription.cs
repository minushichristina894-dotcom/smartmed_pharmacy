using System;
using smartmed_pharmacy.Helpers;

namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Inheritance: Prescription extends PharmacyDocument with image and doctor details.
    /// OOP - Encapsulation: prescription data is stored in one model class.
    /// </summary>
    public class Prescription : PharmacyDocument
    {
        public string ImagePath { get; set; }
        public string DoctorName { get; set; }
        public string Note { get; set; }
        public string RequiredMedicine { get; set; }
        public PrescriptionStatus Status { get; set; } = PrescriptionStatus.Pending;

        public string DisplayId
        {
            get { return "#" + Id.ToString("000"); }
        }

        public string DisplayStatus
        {
            get { return PrescriptionStatusHelper.GetStatusText(Status); }
        }

        public string PreviousUploadLine
        {
            get { return DisplayId + "  Status: " + DisplayStatus; }
        }

        public override string DisplaySummary
        {
            get
            {
                return DisplayId + " - " + RequiredMedicine + " (" + DisplayStatus + ")";
            }
        }
    }
}
