using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Helpers
{
    /// <summary>
    /// OOP - Encapsulation: central helper for prescription status display text.
    /// </summary>
    public static class PrescriptionStatusHelper
    {
        public static string GetStatusText(PrescriptionStatus status)
        {
            switch (status)
            {
                case PrescriptionStatus.Approved:
                    return "Approved";
                case PrescriptionStatus.Rejected:
                    return "Rejected";
                default:
                    return "Pending Review";
            }
        }
    }
}
