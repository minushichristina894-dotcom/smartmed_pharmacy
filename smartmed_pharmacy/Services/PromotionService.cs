using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using smartmed_pharmacy.Data;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Polymorphism: concrete promotion service that loads offers from SQL Server.
    /// </summary>
    public class PromotionService : IPromotionService
    {
        private readonly List<Promotion> _promotions;
        private readonly IMedicineStoreService _medicineStoreService;

        public PromotionService(IMedicineStoreService medicineStoreService)
        {
            _medicineStoreService = medicineStoreService;
            _promotions = LoadPromotions();
        }

        public List<MedicineOfferDetail> GetActiveMedicineOffers()
        {
            DateTime today = DateTime.Today;
            List<MedicineOfferDetail> offers = new List<MedicineOfferDetail>();

            foreach (Promotion promotion in _promotions.Where(p => p.IsActive(today)))
            {
                MedicineItem medicine = _medicineStoreService.GetMedicineById(promotion.MedicineId);
                if (medicine == null)
                {
                    continue;
                }

                MedicinePriceOption priceOption = GetOfferPriceOption(medicine, promotion.MedicineId);
                if (priceOption == null)
                {
                    continue;
                }

                offers.Add(new MedicineOfferDetail
                {
                    Promotion = promotion,
                    Medicine = medicine,
                    PriceOption = priceOption
                });
            }

            return offers;
        }

        public List<string> GetSpecialPromotions()
        {
            return new List<string>
            {
                "Buy 2 Get 1 Free",
                "Weekend Pharmacy Sale"
            };
        }

        private static List<Promotion> LoadPromotions()
        {
            List<Promotion> promotions = new List<Promotion>();
            const string sql = "SELECT PromotionID, MedicineID, DiscountPercentage, StartDate, EndDate FROM Promotions";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        promotions.Add(new Promotion
                        {
                            PromotionId = reader.GetInt32(reader.GetOrdinal("PromotionID")),
                            MedicineId = reader.GetInt32(reader.GetOrdinal("MedicineID")),
                            DiscountPercentage = reader.GetDecimal(reader.GetOrdinal("DiscountPercentage")),
                            StartDate = reader.GetDateTime(reader.GetOrdinal("StartDate")),
                            EndDate = reader.GetDateTime(reader.GetOrdinal("EndDate"))
                        });
                    }
                }
            }

            return promotions;
        }

        private static MedicinePriceOption GetOfferPriceOption(MedicineItem medicine, int medicineId)
        {
            if (medicine.PriceOptions == null || medicine.PriceOptions.Count == 0)
            {
                return null;
            }

            if (medicineId == 1)
            {
                return medicine.PriceOptions.FirstOrDefault(option =>
                    option.OptionName.Equals("Strip", StringComparison.OrdinalIgnoreCase))
                    ?? medicine.PriceOptions.First();
            }

            return medicine.PriceOptions.First();
        }
    }
}
