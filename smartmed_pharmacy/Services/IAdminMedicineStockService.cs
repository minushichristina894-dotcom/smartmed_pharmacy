using System.Collections.Generic;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Abstraction: contract for admin medicine stock CRUD operations.
    /// </summary>
    public interface IAdminMedicineStockService
    {
        List<MedicineStockRow> SearchStock(string searchText);

        MedicineStockDetail GetStockDetail(int medicineId);

        int CreateStock(MedicineStockDetail detail);

        bool UpdateStock(MedicineStockDetail detail);

        bool DeleteStock(int medicineId);

        List<string> GetCategories();
    }
}
