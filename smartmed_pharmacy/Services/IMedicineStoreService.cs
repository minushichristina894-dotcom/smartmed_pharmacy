using System.Collections.Generic;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Abstraction: contract for medicine search/filter operations.
    /// </summary>
    public interface IMedicineStoreService
    {
        List<MedicineItem> SearchMedicines(string searchText, string category, decimal? minPrice, decimal? maxPrice);

        List<string> GetCategories();

        List<string> GetCategoryFilters();

        List<string> GetSpecialOffers();

        MedicineItem GetMedicineById(int medicineId);

        int GetTotalStock();

        bool ReduceStock(string medicineName, int quantity);
    }
}
