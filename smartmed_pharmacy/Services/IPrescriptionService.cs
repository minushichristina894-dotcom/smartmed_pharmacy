using System.Collections.Generic;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Abstraction: contract for prescription upload and review operations.
    /// </summary>
    public interface IPrescriptionService
    {
        Prescription SubmitPrescription(Prescription prescription, string sourceImagePath);

        List<Prescription> GetPrescriptionsByCustomerId(int customerId);

        List<Prescription> GetPrescriptionsByUsername(string username);

        void EnsureDemoPrescriptions(int customerId);

        bool UpdatePrescriptionStatus(int prescriptionId, PrescriptionStatus status);
    }
}
