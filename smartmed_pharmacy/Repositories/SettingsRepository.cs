using System;
using System.Data.SqlClient;
using smartmed_pharmacy.Data;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Repositories
{
    /// <summary>
    /// OOP - Abstraction: contract for pharmacy and admin notification settings.
    /// </summary>
    public interface ISettingsRepository
    {
        AdminNotificationSettings GetNotificationSettings(int adminId);

        void SaveNotificationSettings(int adminId, AdminNotificationSettings settings);

        PharmacyInfo GetPharmacyInfo();

        void SavePharmacyInfo(PharmacyInfo pharmacyInfo);
    }

    /// <summary>
    /// OOP - Polymorphism: SQL Server repository for app settings tables.
    /// </summary>
    public class SettingsRepository : ISettingsRepository
    {
        public AdminNotificationSettings GetNotificationSettings(int adminId)
        {
            const string sql = @"
                SELECT LowStockAlert, OrderNotification, ExpiryAlert
                FROM AdminNotificationSettings
                WHERE AdminID = @AdminId";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@AdminId", adminId);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return new AdminNotificationSettings();
                    }

                    return new AdminNotificationSettings
                    {
                        LowStockAlert = reader.GetBoolean(reader.GetOrdinal("LowStockAlert")),
                        OrderNotification = reader.GetBoolean(reader.GetOrdinal("OrderNotification")),
                        ExpiryAlert = reader.GetBoolean(reader.GetOrdinal("ExpiryAlert"))
                    };
                }
            }
        }

        public void SaveNotificationSettings(int adminId, AdminNotificationSettings settings)
        {
            const string sql = @"
                UPDATE AdminNotificationSettings
                SET LowStockAlert = @LowStockAlert,
                    OrderNotification = @OrderNotification,
                    ExpiryAlert = @ExpiryAlert
                WHERE AdminID = @AdminId";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@AdminId", adminId);
                command.Parameters.AddWithValue("@LowStockAlert", settings.LowStockAlert);
                command.Parameters.AddWithValue("@OrderNotification", settings.OrderNotification);
                command.Parameters.AddWithValue("@ExpiryAlert", settings.ExpiryAlert);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public PharmacyInfo GetPharmacyInfo()
        {
            const string sql = @"
                SELECT TOP 1 PharmacyName, Contact
                FROM PharmacySettings
                ORDER BY SettingID";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return new PharmacyInfo
                        {
                            Name = "SmartMed Pharmacy",
                            Contact = string.Empty
                        };
                    }

                    return new PharmacyInfo
                    {
                        Name = reader["PharmacyName"].ToString(),
                        Contact = reader["Contact"] == DBNull.Value ? string.Empty : reader["Contact"].ToString()
                    };
                }
            }
        }

        public void SavePharmacyInfo(PharmacyInfo pharmacyInfo)
        {
            const string sql = @"
                UPDATE PharmacySettings
                SET PharmacyName = @PharmacyName,
                    Contact = @Contact
                WHERE SettingID = (SELECT MIN(SettingID) FROM PharmacySettings)";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@PharmacyName", pharmacyInfo.Name ?? string.Empty);
                command.Parameters.AddWithValue("@Contact", (object)pharmacyInfo.Contact ?? DBNull.Value);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}
