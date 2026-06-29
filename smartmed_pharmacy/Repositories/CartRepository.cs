using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using smartmed_pharmacy.Data;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Repositories
{
    /// <summary>
    /// OOP - Abstraction: contract for shopping cart data access.
    /// </summary>
    public interface ICartRepository
    {
        List<CartItem> GetItems(string username);

        void AddOrUpdateItem(string username, CartItem item);

        void RemoveItem(string username, Guid itemId);

        void UpdateQuantity(string username, Guid itemId, int quantity);

        void Clear(string username);
    }

    /// <summary>
    /// OOP - Polymorphism: SQL Server repository for customer carts.
    /// </summary>
    public class CartRepository : ICartRepository
    {
        public List<CartItem> GetItems(string username)
        {
            List<CartItem> items = new List<CartItem>();
            const string sql = @"
                SELECT CartItemID, MedicineName, BuyType, Quantity, UnitPrice
                FROM CartItems
                WHERE Username = @Username";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Username", NormalizeUsername(username));
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new CartItem
                        {
                            Id = reader.GetGuid(reader.GetOrdinal("CartItemID")),
                            MedicineName = reader["MedicineName"].ToString(),
                            BuyType = reader["BuyType"].ToString(),
                            Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                            UnitPrice = reader.GetDecimal(reader.GetOrdinal("UnitPrice"))
                        });
                    }
                }
            }

            return items;
        }

        public void AddOrUpdateItem(string username, CartItem item)
        {
            string key = NormalizeUsername(username);
            CartItem existing = GetItems(key).Find(cartItem =>
                cartItem.MedicineName.Equals(item.MedicineName, StringComparison.OrdinalIgnoreCase) &&
                cartItem.BuyType.Equals(item.BuyType, StringComparison.OrdinalIgnoreCase));

            if (existing != null)
            {
                UpdateQuantity(key, existing.Id, existing.Quantity + item.Quantity);
                item.Id = existing.Id;
                return;
            }

            const string sql = @"
                INSERT INTO CartItems (CartItemID, Username, MedicineName, BuyType, Quantity, UnitPrice)
                VALUES (@CartItemId, @Username, @MedicineName, @BuyType, @Quantity, @UnitPrice)";

            if (item.Id == Guid.Empty)
            {
                item.Id = Guid.NewGuid();
            }

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@CartItemId", item.Id);
                command.Parameters.AddWithValue("@Username", key);
                command.Parameters.AddWithValue("@MedicineName", item.MedicineName);
                command.Parameters.AddWithValue("@BuyType", item.BuyType);
                command.Parameters.AddWithValue("@Quantity", item.Quantity);
                command.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void RemoveItem(string username, Guid itemId)
        {
            const string sql = "DELETE FROM CartItems WHERE Username = @Username AND CartItemID = @CartItemId";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Username", NormalizeUsername(username));
                command.Parameters.AddWithValue("@CartItemId", itemId);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void UpdateQuantity(string username, Guid itemId, int quantity)
        {
            const string sql = @"
                UPDATE CartItems
                SET Quantity = @Quantity
                WHERE Username = @Username AND CartItemID = @CartItemId";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Username", NormalizeUsername(username));
                command.Parameters.AddWithValue("@CartItemId", itemId);
                command.Parameters.AddWithValue("@Quantity", quantity);
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void Clear(string username)
        {
            const string sql = "DELETE FROM CartItems WHERE Username = @Username";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Username", NormalizeUsername(username));
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        private static string NormalizeUsername(string username)
        {
            return string.IsNullOrWhiteSpace(username) ? "guest" : username.Trim();
        }
    }
}
