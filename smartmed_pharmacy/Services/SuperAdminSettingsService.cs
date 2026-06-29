using System;
using System.Collections.Generic;
using System.IO;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Repositories;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Polymorphism: concrete super-admin settings service for profile and system controls.
    /// </summary>
    public class SuperAdminSettingsService : ISuperAdminSettingsService
    {
        private readonly IAdminRepository _adminRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly SuperAdminSystemSettings _systemSettings;
        private readonly PharmacyInfo _pharmacyInfo;

        public SuperAdminSettingsService(
            IAdminRepository adminRepository,
            ICustomerRepository customerRepository)
        {
            _adminRepository = adminRepository;
            _customerRepository = customerRepository;
            _systemSettings = new SuperAdminSystemSettings();
            _pharmacyInfo = new PharmacyInfo
            {
                Name = "SmartMed Pharmacy",
                Contact = "0771234567 | info@smartmed.lk"
            };
        }

        public SuperAdminSettingsOverview GetSettings(string username)
        {
            Admin admin = _adminRepository.ReadByUsername(username);
            if (admin == null)
            {
                throw new InvalidOperationException("Super Admin profile not found.");
            }

            // OOP - Inheritance: overview extends admin settings with system block
            return new SuperAdminSettingsOverview
            {
                Profile = admin,
                Pharmacy = _pharmacyInfo,
                Notifications = new AdminNotificationSettings
                {
                    LowStockAlert = _systemSettings.LowStockNotification
                },
                SystemSettings = new SuperAdminSystemSettings
                {
                    LowStockNotification = _systemSettings.LowStockNotification,
                    LastBackupFile = _systemSettings.LastBackupFile
                }
            };
        }

        public void UpdateProfile(string username, string name, string email)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name is required.");
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Email is required.");
            }

            Admin admin = _adminRepository.ReadByUsername(username);
            if (admin == null)
            {
                throw new InvalidOperationException("Super Admin profile not found.");
            }

            admin.Name = name.Trim();
            admin.Email = email.Trim();
            _adminRepository.Update(admin);
        }

        public void ChangePassword(string username, string currentPassword, string newPassword, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(currentPassword))
            {
                throw new ArgumentException("Current password is required.");
            }

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                throw new ArgumentException("New password is required.");
            }

            if (newPassword.Length < 6)
            {
                throw new ArgumentException("New password must be at least 6 characters.");
            }

            if (!string.Equals(newPassword, confirmPassword, StringComparison.Ordinal))
            {
                throw new ArgumentException("New password and confirm password do not match.");
            }

            if (!_adminRepository.ValidatePassword(username, currentPassword))
            {
                throw new UnauthorizedAccessException("Current password is incorrect.");
            }

            Admin admin = _adminRepository.ReadByUsername(username);
            admin.Password = newPassword;
            _adminRepository.Update(admin);
        }

        public void SaveSystemSettings(SuperAdminSystemSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            _systemSettings.LowStockNotification = settings.LowStockNotification;
            _systemSettings.LastBackupFile = settings.LastBackupFile;
        }

        public string BackupData(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Please choose a backup file location.");
            }

            List<string> lines = new List<string>
            {
                "SMARTMED PHARMACY - SYSTEM BACKUP",
                "Generated: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"),
                string.Empty,
                "Admins: " + _adminRepository.ReadAll().Count,
                "Customers: " + _customerRepository.ReadAll().Count,
                "Low Stock Notification: " + (_systemSettings.LowStockNotification ? "ON" : "OFF"),
                "Pharmacy: " + _pharmacyInfo.Name
            };

            File.WriteAllLines(filePath, lines);
            _systemSettings.LastBackupFile = filePath;
            return filePath;
        }
    }
}
