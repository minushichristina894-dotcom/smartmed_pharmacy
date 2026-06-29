using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using smartmed_pharmacy.Data;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Repositories
{
    /// <summary>
    /// OOP - Abstraction: contract for prescription data access.
    /// </summary>
    public interface IPrescriptionRepository
    {
        Prescription Create(Prescription prescription);

        List<Prescription> GetByCustomerId(int customerId);

        bool UpdateStatus(int prescriptionId, PrescriptionStatus status);

        bool UpdateImagePath(int prescriptionId, string imagePath);
    }

    /// <summary>
    /// OOP - Polymorphism: SQL Server repository for prescription uploads.
    /// </summary>
    public class PrescriptionRepository : IPrescriptionRepository
    {
        public Prescription Create(Prescription prescription)
        {
            const string sql = @"
                INSERT INTO Prescriptions (CustomerID, ImagePath, DoctorName, Note, RequiredMedicine, Status, UploadedDate)
                OUTPUT INSERTED.PrescriptionID
                VALUES (@CustomerId, @ImagePath, @DoctorName, @Note, @RequiredMedicine, @Status, @UploadedDate)";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@CustomerId", prescription.CustomerId);
                command.Parameters.AddWithValue("@ImagePath", (object)prescription.ImagePath ?? DBNull.Value);
                command.Parameters.AddWithValue("@DoctorName", (object)prescription.DoctorName ?? DBNull.Value);
                command.Parameters.AddWithValue("@Note", (object)prescription.Note ?? DBNull.Value);
                command.Parameters.AddWithValue("@RequiredMedicine", (object)prescription.RequiredMedicine ?? DBNull.Value);
                command.Parameters.AddWithValue("@Status", prescription.Status.ToString());
                command.Parameters.AddWithValue("@UploadedDate", prescription.UploadedDate);
                connection.Open();
                prescription.Id = (int)command.ExecuteScalar();
            }

            return prescription;
        }

        public List<Prescription> GetByCustomerId(int customerId)
        {
            List<Prescription> prescriptions = new List<Prescription>();
            const string sql = @"
                SELECT *
                FROM Prescriptions
                WHERE CustomerID = @CustomerId
                ORDER BY UploadedDate DESC";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@CustomerId", customerId);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        prescriptions.Add(MapPrescription(reader));
                    }
                }
            }

            return prescriptions;
        }

        public bool UpdateStatus(int prescriptionId, PrescriptionStatus status)
        {
            const string sql = "UPDATE Prescriptions SET Status = @Status WHERE PrescriptionID = @PrescriptionId";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@PrescriptionId", prescriptionId);
                command.Parameters.AddWithValue("@Status", status.ToString());
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        public bool UpdateImagePath(int prescriptionId, string imagePath)
        {
            const string sql = "UPDATE Prescriptions SET ImagePath = @ImagePath WHERE PrescriptionID = @PrescriptionId";

            using (SqlConnection connection = DatabaseHelper.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@PrescriptionId", prescriptionId);
                command.Parameters.AddWithValue("@ImagePath", (object)imagePath ?? DBNull.Value);
                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        private static Prescription MapPrescription(SqlDataReader reader)
        {
            return new Prescription
            {
                Id = reader.GetInt32(reader.GetOrdinal("PrescriptionID")),
                CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerID")),
                ImagePath = reader["ImagePath"] == DBNull.Value ? null : reader["ImagePath"].ToString(),
                DoctorName = reader["DoctorName"] == DBNull.Value ? null : reader["DoctorName"].ToString(),
                Note = reader["Note"] == DBNull.Value ? null : reader["Note"].ToString(),
                RequiredMedicine = reader["RequiredMedicine"] == DBNull.Value ? null : reader["RequiredMedicine"].ToString(),
                Status = (PrescriptionStatus)Enum.Parse(typeof(PrescriptionStatus), reader["Status"].ToString()),
                UploadedDate = reader.GetDateTime(reader.GetOrdinal("UploadedDate"))
            };
        }
    }
}
