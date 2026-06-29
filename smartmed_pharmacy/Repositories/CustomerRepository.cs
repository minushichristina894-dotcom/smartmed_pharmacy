using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using smartmed_pharmacy.Data;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Repositories
{
    /// <summary>
    /// OOP - Polymorphism: SQL Server repository for customer data.
    /// </summary>
    public class CustomerRepository : ICustomerRepository
    {
        public Customer Create(Customer customer)
        {
            if (customer.MemberSince == default(DateTime))
            {
                customer.MemberSince = DateTime.Now;
            }

            const string sql = @"
                INSERT INTO Customers (FullName, Username, Email, PhoneNumber, Address, Password, ProfileImagePath, MemberSince, Status)
                OUTPUT INSERTED.CustomerID
                VALUES (@FullName, @Username, @Email, @PhoneNumber, @Address, @Password, @ProfileImagePath, @MemberSince, @Status)";

            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    AddCustomerParameters(command, customer);
                    connection.Open();
                    customer.Id = (int)command.ExecuteScalar();
                }
            }
            catch (SqlException ex)
            {
                throw new InvalidOperationException(
                    "Could not save customer to SQL Server (MSI). Make sure SmartMedPharmacy database is running.",
                    ex);
            }

            return customer;
        }

        public Customer Read(int id)
        {
            const string sql = "SELECT * FROM Customers WHERE CustomerID = @Id";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    return reader.Read() ? MapCustomer(reader) : null;
                }
            }
        }

        public Customer ReadByUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return null;
            }

            const string sql = "SELECT * FROM Customers WHERE Username = @Username";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Username", username.Trim());
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    return reader.Read() ? MapCustomer(reader) : null;
                }
            }
        }

        public Customer ReadByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            const string sql = "SELECT * FROM Customers WHERE Email = @Email";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Email", email.Trim());
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    return reader.Read() ? MapCustomer(reader) : null;
                }
            }
        }

        public List<Customer> ReadAll()
        {
            List<Customer> customers = new List<Customer>();
            const string sql = "SELECT * FROM Customers ORDER BY CustomerID";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        customers.Add(MapCustomer(reader));
                    }
                }
            }

            return customers;
        }

        public bool Update(Customer customer)
        {
            const string sql = @"
                UPDATE Customers
                SET FullName = @FullName,
                    Username = @Username,
                    Email = @Email,
                    PhoneNumber = @PhoneNumber,
                    Address = @Address,
                    Password = @Password,
                    ProfileImagePath = @ProfileImagePath,
                    MemberSince = @MemberSince,
                    Status = @Status
                WHERE CustomerID = @Id";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Id", customer.Id);
                AddCustomerParameters(command, customer);
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            const string sql = "DELETE FROM Customers WHERE CustomerID = @Id";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        private static void AddCustomerParameters(SqlCommand command, Customer customer)
        {
            command.Parameters.AddWithValue("@FullName", customer.FullName ?? string.Empty);
            command.Parameters.AddWithValue("@Username", customer.Username ?? string.Empty);
            command.Parameters.AddWithValue("@Email", customer.Email ?? string.Empty);
            command.Parameters.AddWithValue("@PhoneNumber", (object)customer.PhoneNumber ?? DBNull.Value);
            command.Parameters.AddWithValue("@Address", (object)customer.Address ?? DBNull.Value);
            command.Parameters.AddWithValue("@Password", customer.Password ?? string.Empty);
            command.Parameters.AddWithValue("@ProfileImagePath", (object)customer.ProfileImagePath ?? DBNull.Value);
            command.Parameters.AddWithValue("@MemberSince", customer.MemberSince);
            command.Parameters.AddWithValue("@Status", customer.Status ?? "Active");
        }

        private static Customer MapCustomer(SqlDataReader reader)
        {
            return new Customer
            {
                Id = reader.GetInt32(reader.GetOrdinal("CustomerID")),
                FullName = reader["FullName"].ToString(),
                Username = reader["Username"].ToString(),
                Email = reader["Email"].ToString(),
                PhoneNumber = reader["PhoneNumber"] == DBNull.Value ? null : reader["PhoneNumber"].ToString(),
                Address = reader["Address"] == DBNull.Value ? null : reader["Address"].ToString(),
                Password = reader["Password"].ToString(),
                ProfileImagePath = reader["ProfileImagePath"] == DBNull.Value ? null : reader["ProfileImagePath"].ToString(),
                MemberSince = reader.GetDateTime(reader.GetOrdinal("MemberSince")),
                Status = reader["Status"].ToString()
            };
        }
    }
}
