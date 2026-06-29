using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Abstraction: contract for super-admin profile, password, and system settings.
    /// </summary>
    public interface ISuperAdminSettingsService
    {
        SuperAdminSettingsOverview GetSettings(string username);

        void UpdateProfile(string username, string name, string email);

        void ChangePassword(string username, string currentPassword, string newPassword, string confirmPassword);

        void SaveSystemSettings(SuperAdminSystemSettings settings);

        string BackupData(string filePath);
    }
}
