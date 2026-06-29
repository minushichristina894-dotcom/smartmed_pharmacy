using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Repositories;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Polymorphism: concrete prescription service backed by SQL Server.
    /// </summary>
    public class PrescriptionService : IPrescriptionService
    {
        private readonly IPrescriptionRepository _prescriptionRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly string _uploadFolder;

        public PrescriptionService(
            ICustomerRepository customerRepository,
            IPrescriptionRepository prescriptionRepository)
        {
            _customerRepository = customerRepository;
            _prescriptionRepository = prescriptionRepository;
            _uploadFolder = Path.Combine(Application.StartupPath, "PrescriptionUploads");

            if (!Directory.Exists(_uploadFolder))
            {
                Directory.CreateDirectory(_uploadFolder);
            }
        }

        public Prescription SubmitPrescription(Prescription prescription, string sourceImagePath)
        {
            if (prescription == null)
            {
                throw new ArgumentNullException(nameof(prescription));
            }

            if (string.IsNullOrWhiteSpace(sourceImagePath) || !File.Exists(sourceImagePath))
            {
                throw new InvalidOperationException("Please choose a valid prescription image.");
            }

            if (string.IsNullOrWhiteSpace(prescription.DoctorName))
            {
                throw new InvalidOperationException("Doctor name is required.");
            }

            if (string.IsNullOrWhiteSpace(prescription.RequiredMedicine))
            {
                throw new InvalidOperationException("Medicine required is required.");
            }

            prescription.UploadedDate = DateTime.Now;
            prescription.Status = PrescriptionStatus.Pending;
            prescription.ImagePath = string.Empty;

            _prescriptionRepository.Create(prescription);
            prescription.ImagePath = SavePrescriptionImage(sourceImagePath, prescription.Id);
            _prescriptionRepository.UpdateImagePath(prescription.Id, prescription.ImagePath);
            return prescription;
        }

        public List<Prescription> GetPrescriptionsByCustomerId(int customerId)
        {
            return _prescriptionRepository.GetByCustomerId(customerId);
        }

        public List<Prescription> GetPrescriptionsByUsername(string username)
        {
            Customer customer = _customerRepository.ReadByUsername(username);

            if (customer == null)
            {
                return new List<Prescription>();
            }

            return GetPrescriptionsByCustomerId(customer.Id);
        }

        public void EnsureDemoPrescriptions(int customerId)
        {
            if (_prescriptionRepository.GetByCustomerId(customerId).Count > 0)
            {
                return;
            }

            _prescriptionRepository.Create(new Prescription
            {
                CustomerId = customerId,
                DoctorName = "Dr. Silva",
                Note = "Take after meals",
                RequiredMedicine = "PANADOL",
                ImagePath = string.Empty,
                UploadedDate = DateTime.Now.AddDays(-2),
                Status = PrescriptionStatus.Pending
            });

            _prescriptionRepository.Create(new Prescription
            {
                CustomerId = customerId,
                DoctorName = "Dr. Perera",
                Note = "Vitamin supplement",
                RequiredMedicine = "VITAMIN C",
                ImagePath = string.Empty,
                UploadedDate = DateTime.Now.AddDays(-5),
                Status = PrescriptionStatus.Approved
            });
        }

        public bool UpdatePrescriptionStatus(int prescriptionId, PrescriptionStatus status)
        {
            return _prescriptionRepository.UpdateStatus(prescriptionId, status);
        }

        private string SavePrescriptionImage(string sourceImagePath, int prescriptionId)
        {
            string extension = Path.GetExtension(sourceImagePath);
            string fileName = "prescription_" + prescriptionId + extension;
            string destinationPath = Path.Combine(_uploadFolder, fileName);
            File.Copy(sourceImagePath, destinationPath, true);
            return destinationPath;
        }
    }
}
