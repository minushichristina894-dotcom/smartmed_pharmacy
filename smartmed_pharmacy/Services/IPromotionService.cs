using System.Collections.Generic;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Abstraction: contract for promotion and offer operations.
    /// </summary>
    public interface IPromotionService
    {
        List<MedicineOfferDetail> GetActiveMedicineOffers();

        List<string> GetSpecialPromotions();
    }
}
