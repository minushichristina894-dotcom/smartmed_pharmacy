using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using smartmed_pharmacy.Data;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Repositories
{
    /// <summary>
    /// OOP - Abstraction: contract for order data access.
    /// </summary>
    public interface IOrderRepository
    {
        PharmacyOrder Create(PharmacyOrder order);

        PharmacyOrder GetById(int orderId);

        List<PharmacyOrder> GetByUsername(string username);

        List<PharmacyOrder> GetAll();

        bool UpdateStatus(int orderId, OrderStatus status);
    }

    /// <summary>
    /// OOP - Polymorphism: SQL Server repository for pharmacy orders.
    /// </summary>
    public class OrderRepository : IOrderRepository
    {
        public PharmacyOrder Create(PharmacyOrder order)
        {
            const string sql = @"
                INSERT INTO Orders (Username, OrderDate, PaymentMethod, SubTotal, Discount, FinalTotal, Status)
                OUTPUT INSERTED.OrderID
                VALUES (@Username, @OrderDate, @PaymentMethod, @SubTotal, @Discount, @FinalTotal, @Status)";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Username", order.Username);
                    command.Parameters.AddWithValue("@OrderDate", order.OrderDate);
                    command.Parameters.AddWithValue("@PaymentMethod", (object)order.PaymentMethod ?? DBNull.Value);
                    command.Parameters.AddWithValue("@SubTotal", order.SubTotal);
                    command.Parameters.AddWithValue("@Discount", order.Discount);
                    command.Parameters.AddWithValue("@FinalTotal", order.FinalTotal);
                    command.Parameters.AddWithValue("@Status", order.Status.ToString());
                    order.OrderId = (int)command.ExecuteScalar();
                }

                SaveOrderDetails(connection, order);
            }

            return order;
        }

        public PharmacyOrder GetById(int orderId)
        {
            const string sql = "SELECT * FROM Orders WHERE OrderID = @OrderId";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@OrderId", orderId);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    PharmacyOrder order = MapOrder(reader);
                    order.Details = GetOrderDetails(order.OrderId);
                    return order;
                }
            }
        }

        public List<PharmacyOrder> GetByUsername(string username)
        {
            return GetAll()
                .Where(order => order.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<PharmacyOrder> GetAll()
        {
            List<PharmacyOrder> orders = new List<PharmacyOrder>();
            const string sql = "SELECT * FROM Orders ORDER BY OrderDate DESC";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(MapOrder(reader));
                    }
                }
            }

            foreach (PharmacyOrder order in orders)
            {
                order.Details = GetOrderDetails(order.OrderId);
            }

            return orders;
        }

        public bool UpdateStatus(int orderId, OrderStatus status)
        {
            const string sql = "UPDATE Orders SET Status = @Status WHERE OrderID = @OrderId";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@OrderId", orderId);
                command.Parameters.AddWithValue("@Status", status.ToString());
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        private static void SaveOrderDetails(SqlConnection connection, PharmacyOrder order)
        {
            const string sql = @"
                INSERT INTO OrderDetails (OrderID, MedicineName, BuyType, Quantity, UnitPrice)
                VALUES (@OrderId, @MedicineName, @BuyType, @Quantity, @UnitPrice)";

            foreach (OrderDetail detail in order.Details)
            {
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@OrderId", order.OrderId);
                    command.Parameters.AddWithValue("@MedicineName", detail.MedicineName);
                    command.Parameters.AddWithValue("@BuyType", detail.BuyType);
                    command.Parameters.AddWithValue("@Quantity", detail.Quantity);
                    command.Parameters.AddWithValue("@UnitPrice", detail.UnitPrice);
                    command.ExecuteNonQuery();
                }
            }
        }

        private static List<OrderDetail> GetOrderDetails(int orderId)
        {
            List<OrderDetail> details = new List<OrderDetail>();
            const string sql = @"
                SELECT MedicineName, BuyType, Quantity, UnitPrice
                FROM OrderDetails
                WHERE OrderID = @OrderId";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@OrderId", orderId);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        details.Add(new OrderDetail
                        {
                            MedicineName = reader["MedicineName"].ToString(),
                            BuyType = reader["BuyType"].ToString(),
                            Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                            UnitPrice = reader.GetDecimal(reader.GetOrdinal("UnitPrice"))
                        });
                    }
                }
            }

            return details;
        }

        private static PharmacyOrder MapOrder(SqlDataReader reader)
        {
            return new PharmacyOrder
            {
                OrderId = reader.GetInt32(reader.GetOrdinal("OrderID")),
                Username = reader["Username"].ToString(),
                OrderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate")),
                PaymentMethod = reader["PaymentMethod"] == DBNull.Value ? null : reader["PaymentMethod"].ToString(),
                SubTotal = reader.GetDecimal(reader.GetOrdinal("SubTotal")),
                Discount = reader.GetDecimal(reader.GetOrdinal("Discount")),
                FinalTotal = reader.GetDecimal(reader.GetOrdinal("FinalTotal")),
                Status = (OrderStatus)Enum.Parse(typeof(OrderStatus), reader["Status"].ToString())
            };
        }
    }
}
