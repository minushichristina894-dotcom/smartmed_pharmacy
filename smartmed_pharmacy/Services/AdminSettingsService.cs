using System;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Repositories;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Polymorphism: concrete admin settings service backed by SQL Server.
    /// </summary>
    public class AdminSettingsService : IAdminSettingsService
    {
        private readonly IAdminRepository _adminRepository;
        private readonly ISettingsRepository _settingsRepository;

        public AdminSettingsService(IAdminRepository adminRepository, ISettingsRepository settingsRepository)
        {
            _adminRepository = adminRepository;
            _settingsRepository = settingsRepository;
        }

        public AdminSettingsOverview GetSettings(string username)
        {
            Admin admin = _adminRepository.ReadByUsername(username);
            if (admin == null)
            {
                throw new InvalidOperationException("Admin profile not found.");
            }

            return new AdminSettingsOverview
            {
                Profile = admin,
                Notifications = _settingsRepository.GetNotificationSettings(admin.AdminID),
                Pharmacy = _settingsRepository.GetPharmacyInfo()
            };
        }

        public void UpdateProfile(string username, string name, string email, string phone)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Admin name is required.");
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Email is required.");
            }

            if (string.IsNullOrWhiteSpace(phone))
            {
                throw new ArgumentException("Phone number is required.");
            }

            Admin admin = _adminRepository.ReadByUsername(username);
            if (admin == null)
            {
                throw new InvalidOperationException("Admin profile not found.");
            }

            admin.Name = name.Trim();
            admin.Email = email.Trim();
            admin.Phone = phone.Trim();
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

        public void SaveNotificationSettings(string username, AdminNotificationSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            Admin admin = _adminRepository.ReadByUsername(username);
            if (admin == null)
            {
                throw new InvalidOperationException("Admin profile not found.");
            }

            _settingsRepository.SaveNotificationSettings(admin.AdminID, settings);
        }
    }
}
