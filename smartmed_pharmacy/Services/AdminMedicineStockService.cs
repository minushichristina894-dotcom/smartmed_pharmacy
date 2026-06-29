using System;
using System.Collections.Generic;
using System.Linq;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Repositories;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Polymorphism: concrete admin stock service backed by SQL Server.
    /// </summary>
    public class AdminMedicineStockService : IAdminMedicineStockService
    {
        private readonly IMedicineRepository _medicineRepository;

        public AdminMedicineStockService(IMedicineRepository medicineRepository)
        {
            _medicineRepository = medicineRepository;
        }

        public List<MedicineStockRow> SearchStock(string searchText)
        {
            IEnumerable<MedicineItem> query = _medicineRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(item =>
                    item.Name.IndexOf(searchText.Trim(), StringComparison.OrdinalIgnoreCase) >= 0);
            }

            return query
                .OrderBy(item => item.Id)
                .Select(ToStockRow)
                .ToList();
        }

        public MedicineStockDetail GetStockDetail(int medicineId)
        {
            MedicineItem medicine = _medicineRepository.GetById(medicineId);
            if (medicine == null)
            {
                return null;
            }

            return ToStockDetail(medicine);
        }

        public int CreateStock(MedicineStockDetail detail)
        {
            ValidateDetail(detail, isUpdate: false);

            MedicineItem medicine = new MedicineItem
            {
                Name = detail.Name.Trim().ToUpperInvariant(),
                Category = detail.Category,
                Dosage = detail.Dosage,
                Supplier = detail.Supplier,
                BuyType = detail.BuyType,
                StockQuantity = detail.CurrentStock,
                MinimumStockLevel = detail.MinimumStockLevel,
                ExpiryDate = detail.ExpiryDate,
                ExpiryYear = detail.ExpiryDate.Year,
                IsAvailable = detail.CurrentStock > 0,
                PriceOptions = new List<MedicinePriceOption>
                {
                    new MedicinePriceOption
                    {
                        OptionName = detail.BuyType,
                        UnitDescription = "1 " + detail.BuyType,
                        UnitPrice = detail.SellingPrice
                    }
                }
            };

            return _medicineRepository.Create(medicine);
        }

        public bool UpdateStock(MedicineStockDetail detail)
        {
            ValidateDetail(detail, isUpdate: true);

            MedicineItem medicine = _medicineRepository.GetById(detail.Id);
            if (medicine == null)
            {
                return false;
            }

            medicine.Name = detail.Name.Trim().ToUpperInvariant();
            medicine.Category = detail.Category;
            medicine.Dosage = detail.Dosage;
            medicine.Supplier = detail.Supplier;
            medicine.BuyType = detail.BuyType;
            medicine.StockQuantity = detail.CurrentStock;
            medicine.MinimumStockLevel = detail.MinimumStockLevel;
            medicine.ExpiryDate = detail.ExpiryDate;
            medicine.ExpiryYear = detail.ExpiryDate.Year;
            medicine.IsAvailable = detail.CurrentStock > 0;

            if (medicine.PriceOptions.Count == 0)
            {
                medicine.PriceOptions.Add(new MedicinePriceOption());
            }

            medicine.PriceOptions[0].OptionName = detail.BuyType;
            medicine.PriceOptions[0].UnitDescription = "1 " + detail.BuyType;
            medicine.PriceOptions[0].UnitPrice = detail.SellingPrice;
            return _medicineRepository.Update(medicine);
        }

        public bool DeleteStock(int medicineId)
        {
            return _medicineRepository.Delete(medicineId);
        }

        public List<string> GetCategories()
        {
            return new List<string>
            {
                "Pain Relief",
                "Vitamin",
                "Fever",
                "Cold",
                "Syrup"
            };
        }

        private static void ValidateDetail(MedicineStockDetail detail, bool isUpdate)
        {
            if (detail == null)
            {
                throw new ArgumentNullException(nameof(detail));
            }

            if (isUpdate && detail.Id <= 0)
            {
                throw new ArgumentException("Medicine ID is required for update.");
            }

            if (string.IsNullOrWhiteSpace(detail.Name))
            {
                throw new ArgumentException("Medicine name is required.");
            }

            if (string.IsNullOrWhiteSpace(detail.Category))
            {
                throw new ArgumentException("Category is required.");
            }

            if (detail.SellingPrice <= 0)
            {
                throw new ArgumentException("Selling price must be greater than zero.");
            }

            if (detail.CurrentStock < 0)
            {
                throw new ArgumentException("Current stock cannot be negative.");
            }

            if (detail.MinimumStockLevel < 0)
            {
                throw new ArgumentException("Minimum stock level cannot be negative.");
            }
        }

        private static MedicineStockRow ToStockRow(MedicineItem medicine)
        {
            return new MedicineStockRow
            {
                Id = medicine.Id,
                Name = medicine.Name,
                Type = medicine.BuyType,
                Stock = medicine.StockQuantity,
                Min = medicine.MinimumStockLevel,
                Status = StockStatusHelper.GetStockStatus(medicine.StockQuantity, medicine.MinimumStockLevel)
            };
        }

        private static MedicineStockDetail ToStockDetail(MedicineItem medicine)
        {
            decimal sellingPrice = medicine.PriceOptions.Count > 0
                ? medicine.PriceOptions[0].UnitPrice
                : 0m;

            return new MedicineStockDetail
            {
                Id = medicine.Id,
                Name = medicine.Name,
                Category = medicine.Category,
                Dosage = medicine.Dosage,
                SellingPrice = sellingPrice,
                BuyType = medicine.BuyType,
                CurrentStock = medicine.StockQuantity,
                MinimumStockLevel = medicine.MinimumStockLevel,
                Supplier = medicine.Supplier,
                ExpiryDate = medicine.ExpiryDate
            };
        }
    }
}
