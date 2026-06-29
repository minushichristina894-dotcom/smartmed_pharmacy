using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using smartmed_pharmacy.Data;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Repositories
{
    /// <summary>
    /// OOP - Abstraction: contract for medicine data access.
    /// </summary>
    public interface IMedicineRepository
    {
        List<MedicineItem> GetAll();

        MedicineItem GetById(int medicineId);

        MedicineItem GetByName(string medicineName);

        List<MedicineItem> Search(string searchText, string category, decimal? minPrice, decimal? maxPrice);

        List<string> GetCategories();

        int Create(MedicineItem medicine);

        bool Update(MedicineItem medicine);

        bool Delete(int medicineId);

        bool ReduceStock(string medicineName, int quantity);
    }

    /// <summary>
    /// OOP - Polymorphism: SQL Server repository for medicines and price options.
    /// </summary>
    public class MedicineRepository : IMedicineRepository
    {
        public List<MedicineItem> GetAll()
        {
            List<MedicineItem> medicines = new List<MedicineItem>();
            const string sql = "SELECT * FROM Medicines ORDER BY MedicineID";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        medicines.Add(MapMedicine(reader));
                    }
                }
            }

            foreach (MedicineItem medicine in medicines)
            {
                medicine.PriceOptions = GetPriceOptions(medicine.Id);
            }

            return medicines;
        }

        public MedicineItem GetById(int medicineId)
        {
            const string sql = "SELECT * FROM Medicines WHERE MedicineID = @MedicineId";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@MedicineId", medicineId);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    MedicineItem medicine = MapMedicine(reader);
                    medicine.PriceOptions = GetPriceOptions(medicine.Id);
                    return medicine;
                }
            }
        }

        public MedicineItem GetByName(string medicineName)
        {
            if (string.IsNullOrWhiteSpace(medicineName))
            {
                return null;
            }

            return GetAll().FirstOrDefault(item =>
                item.Name.Equals(medicineName.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public List<MedicineItem> Search(string searchText, string category, decimal? minPrice, decimal? maxPrice)
        {
            IEnumerable<MedicineItem> query = GetAll();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(m => m.Name.IndexOf(searchText.Trim(), StringComparison.OrdinalIgnoreCase) >= 0);
            }

            if (!string.IsNullOrWhiteSpace(category) && category != "All Categories" && category != "All")
            {
                query = query.Where(m => string.Equals(m.Category, category, StringComparison.OrdinalIgnoreCase));
            }

            if (minPrice.HasValue)
            {
                query = query.Where(m => m.PriceOptions.Any(p => p.UnitPrice >= minPrice.Value));
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(m => m.PriceOptions.Any(p => p.UnitPrice <= maxPrice.Value));
            }

            return query.ToList();
        }

        public List<string> GetCategories()
        {
            List<string> categories = new List<string>();
            const string sql = "SELECT DISTINCT Category FROM Medicines ORDER BY Category";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categories.Add(reader["Category"].ToString());
                    }
                }
            }

            return categories;
        }

        public int Create(MedicineItem medicine)
        {
            const string sql = @"
                INSERT INTO Medicines (Name, Category, Dosage, Supplier, BuyType, StockQuantity, MinimumStockLevel, IsAvailable, ExpiryYear, ExpiryDate)
                OUTPUT INSERTED.MedicineID
                VALUES (@Name, @Category, @Dosage, @Supplier, @BuyType, @StockQuantity, @MinimumStockLevel, @IsAvailable, @ExpiryYear, @ExpiryDate)";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    AddMedicineParameters(command, medicine);
                    medicine.Id = (int)command.ExecuteScalar();
                }

                SavePriceOptions(connection, medicine);
            }

            return medicine.Id;
        }

        public bool Update(MedicineItem medicine)
        {
            const string sql = @"
                UPDATE Medicines
                SET Name = @Name,
                    Category = @Category,
                    Dosage = @Dosage,
                    Supplier = @Supplier,
                    BuyType = @BuyType,
                    StockQuantity = @StockQuantity,
                    MinimumStockLevel = @MinimumStockLevel,
                    IsAvailable = @IsAvailable,
                    ExpiryYear = @ExpiryYear,
                    ExpiryDate = @ExpiryDate
                WHERE MedicineID = @MedicineId";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@MedicineId", medicine.Id);
                    AddMedicineParameters(command, medicine);

                    if (command.ExecuteNonQuery() <= 0)
                    {
                        return false;
                    }
                }

                using (SqlCommand deleteCommand = new SqlCommand(
                    "DELETE FROM MedicinePriceOptions WHERE MedicineID = @MedicineId", connection))
                {
                    deleteCommand.Parameters.AddWithValue("@MedicineId", medicine.Id);
                    deleteCommand.ExecuteNonQuery();
                }

                SavePriceOptions(connection, medicine);
            }

            return true;
        }

        public bool Delete(int medicineId)
        {
            const string sql = "DELETE FROM Medicines WHERE MedicineID = @MedicineId";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@MedicineId", medicineId);
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool ReduceStock(string medicineName, int quantity)
        {
            MedicineItem medicine = GetByName(medicineName);

            if (medicine == null || quantity <= 0)
            {
                return false;
            }

            medicine.StockQuantity = Math.Max(0, medicine.StockQuantity - quantity);
            medicine.IsAvailable = medicine.StockQuantity > 0;

            const string sql = @"
                UPDATE Medicines
                SET StockQuantity = @StockQuantity,
                    IsAvailable = @IsAvailable
                WHERE MedicineID = @MedicineId";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@MedicineId", medicine.Id);
                command.Parameters.AddWithValue("@StockQuantity", medicine.StockQuantity);
                command.Parameters.AddWithValue("@IsAvailable", medicine.IsAvailable);
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        private static List<MedicinePriceOption> GetPriceOptions(int medicineId)
        {
            List<MedicinePriceOption> options = new List<MedicinePriceOption>();
            const string sql = @"
                SELECT OptionName, UnitDescription, UnitPrice
                FROM MedicinePriceOptions
                WHERE MedicineID = @MedicineId
                ORDER BY PriceOptionID";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@MedicineId", medicineId);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        options.Add(new MedicinePriceOption
                        {
                            OptionName = reader["OptionName"].ToString(),
                            UnitDescription = reader["UnitDescription"] == DBNull.Value
                                ? null
                                : reader["UnitDescription"].ToString(),
                            UnitPrice = reader.GetDecimal(reader.GetOrdinal("UnitPrice"))
                        });
                    }
                }
            }

            return options;
        }

        private static void SavePriceOptions(SqlConnection connection, MedicineItem medicine)
        {
            const string sql = @"
                INSERT INTO MedicinePriceOptions (MedicineID, OptionName, UnitDescription, UnitPrice)
                VALUES (@MedicineId, @OptionName, @UnitDescription, @UnitPrice)";

            foreach (MedicinePriceOption option in medicine.PriceOptions ?? new List<MedicinePriceOption>())
            {
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@MedicineId", medicine.Id);
                    command.Parameters.AddWithValue("@OptionName", option.OptionName ?? string.Empty);
                    command.Parameters.AddWithValue("@UnitDescription", (object)option.UnitDescription ?? DBNull.Value);
                    command.Parameters.AddWithValue("@UnitPrice", option.UnitPrice);
                    command.ExecuteNonQuery();
                }
            }
        }

        private static void AddMedicineParameters(SqlCommand command, MedicineItem medicine)
        {
            command.Parameters.AddWithValue("@Name", medicine.Name ?? string.Empty);
            command.Parameters.AddWithValue("@Category", medicine.Category ?? string.Empty);
            command.Parameters.AddWithValue("@Dosage", (object)medicine.Dosage ?? DBNull.Value);
            command.Parameters.AddWithValue("@Supplier", (object)medicine.Supplier ?? DBNull.Value);
            command.Parameters.AddWithValue("@BuyType", (object)medicine.BuyType ?? DBNull.Value);
            command.Parameters.AddWithValue("@StockQuantity", medicine.StockQuantity);
            command.Parameters.AddWithValue("@MinimumStockLevel", medicine.MinimumStockLevel);
            command.Parameters.AddWithValue("@IsAvailable", medicine.IsAvailable);
            command.Parameters.AddWithValue("@ExpiryYear", medicine.ExpiryYear);
            command.Parameters.AddWithValue("@ExpiryDate", medicine.ExpiryDate);
        }

        private static MedicineItem MapMedicine(SqlDataReader reader)
        {
            return new MedicineItem
            {
                Id = reader.GetInt32(reader.GetOrdinal("MedicineID")),
                Name = reader["Name"].ToString(),
                Category = reader["Category"].ToString(),
                Dosage = reader["Dosage"] == DBNull.Value ? null : reader["Dosage"].ToString(),
                Supplier = reader["Supplier"] == DBNull.Value ? null : reader["Supplier"].ToString(),
                BuyType = reader["BuyType"] == DBNull.Value ? null : reader["BuyType"].ToString(),
                StockQuantity = reader.GetInt32(reader.GetOrdinal("StockQuantity")),
                MinimumStockLevel = reader.GetInt32(reader.GetOrdinal("MinimumStockLevel")),
                IsAvailable = reader.GetBoolean(reader.GetOrdinal("IsAvailable")),
                ExpiryYear = reader.GetInt32(reader.GetOrdinal("ExpiryYear")),
                ExpiryDate = reader.GetDateTime(reader.GetOrdinal("ExpiryDate"))
            };
        }
    }
}
