using System;
using System.Collections.Generic;
using System.Linq;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Repositories;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Polymorphism: concrete implementation of IMedicineStoreService backed by SQL Server.
    /// </summary>
    public class MedicineStoreService : IMedicineStoreService
    {
        private readonly IMedicineRepository _medicineRepository;

        public MedicineStoreService(IMedicineRepository medicineRepository)
        {
            _medicineRepository = medicineRepository;
        }

        public MedicineStoreService()
            : this(new MedicineRepository())
        {
        }

        /// <summary>OOP - Encapsulation: shared medicine access used by admin stock service.</summary>
        internal IMedicineRepository InternalMedicineRepository
        {
            get { return _medicineRepository; }
        }

        public List<MedicineItem> SearchMedicines(string searchText, string category, decimal? minPrice, decimal? maxPrice)
        {
            return _medicineRepository.Search(searchText, category, minPrice, maxPrice);
        }

        public List<string> GetCategories()
        {
            return _medicineRepository.GetCategories();
        }

        public List<string> GetCategoryFilters()
        {
            return new List<string> { "Pain Relief", "Vitamin", "Fever", "Cold" };
        }

        public List<string> GetSpecialOffers()
        {
            return new List<string>
            {
                "💊 Panadol Strip - 10% Discount",
                "💊 Vitamin C Pack - 20% Discount"
            };
        }

        public MedicineItem GetMedicineById(int medicineId)
        {
            return _medicineRepository.GetById(medicineId);
        }

        public int GetTotalStock()
        {
            return _medicineRepository.GetAll().Sum(item => item.StockQuantity);
        }

        public bool ReduceStock(string medicineName, int quantity)
        {
            return _medicineRepository.ReduceStock(medicineName, quantity);
        }
    }
}
