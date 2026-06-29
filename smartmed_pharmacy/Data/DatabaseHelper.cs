using System.Configuration;
using System.Data.SqlClient;

namespace smartmed_pharmacy.Data
{
    /// <summary>
    /// OOP - Singleton pattern: shared SQL Server connection helper for the pharmacy app.
    /// </summary>
    public static class DatabaseHelper
    {
        public static string ConnectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["SmartMedConnection"].ConnectionString;
            }
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static bool TestConnection()
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();
                return connection.State == System.Data.ConnectionState.Open;
            }
        }
    }
}
