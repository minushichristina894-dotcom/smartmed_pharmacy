using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using smartmed_pharmacy.Data;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Repositories
{
    /// <summary>
    /// OOP - Polymorphism: SQL Server repository for admin accounts.
    /// </summary>
    public class AdminRepository : IAdminRepository
    {
        public Admin ReadById(int adminId)
        {
            const string sql = "SELECT * FROM Admins WHERE AdminID = @AdminId";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@AdminId", adminId);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    return reader.Read() ? MapAdmin(reader) : null;
                }
            }
        }

        public Admin ReadByUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return null;
            }

            const string sql = "SELECT * FROM Admins WHERE Username = @Username";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Username", username.Trim());
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    return reader.Read() ? MapAdmin(reader) : null;
                }
            }
        }

        public List<Admin> ReadAll()
        {
            List<Admin> admins = new List<Admin>();
            const string sql = "SELECT * FROM Admins ORDER BY AdminID";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        admins.Add(MapAdmin(reader));
                    }
                }
            }

            return admins;
        }

        public Admin Create(Admin admin)
        {
            const string sql = @"
                INSERT INTO Admins (Username, Name, Email, Phone, Password, Role, Status)
                OUTPUT INSERTED.AdminID
                VALUES (@Username, @Name, @Email, @Phone, @Password, @Role, @Status)";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddAdminParameters(command, admin);
                connection.Open();
                admin.AdminID = (int)command.ExecuteScalar();
            }

            return admin;
        }

        public bool Update(Admin admin)
        {
            const string sql = @"
                UPDATE Admins
                SET Username = @Username,
                    Name = @Name,
                    Email = @Email,
                    Phone = @Phone,
                    Password = @Password,
                    Role = @Role,
                    Status = @Status
                WHERE AdminID = @AdminId";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@AdminId", admin.AdminID);
                AddAdminParameters(command, admin);
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int adminId)
        {
            const string sql = "DELETE FROM Admins WHERE AdminID = @AdminId";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@AdminId", adminId);
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool ValidatePassword(string username, string password)
        {
            Admin admin = ReadByUsername(username);
            return admin != null && admin.Password == password;
        }

        private static void AddAdminParameters(SqlCommand command, Admin admin)
        {
            command.Parameters.AddWithValue("@Username", admin.Username ?? string.Empty);
            command.Parameters.AddWithValue("@Name", admin.Name ?? string.Empty);
            command.Parameters.AddWithValue("@Email", admin.Email ?? string.Empty);
            command.Parameters.AddWithValue("@Phone", (object)admin.Phone ?? DBNull.Value);
            command.Parameters.AddWithValue("@Password", admin.Password ?? string.Empty);
            command.Parameters.AddWithValue("@Role", admin.Role ?? string.Empty);
            command.Parameters.AddWithValue("@Status", admin.Status ?? "Active");
        }

        private static Admin MapAdmin(SqlDataReader reader)
        {
            return new Admin
            {
                AdminID = reader.GetInt32(reader.GetOrdinal("AdminID")),
                Username = reader["Username"].ToString(),
                Name = reader["Name"].ToString(),
                Email = reader["Email"].ToString(),
                Phone = reader["Phone"] == DBNull.Value ? null : reader["Phone"].ToString(),
                Password = reader["Password"].ToString(),
                Role = reader["Role"].ToString(),
                Status = reader["Status"].ToString()
            };
        }
    }
}
