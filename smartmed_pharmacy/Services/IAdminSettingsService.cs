using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Abstraction: contract for admin profile, password, and notification settings.
    /// </summary>
    public interface IAdminSettingsService
    {
        AdminSettingsOverview GetSettings(string username);

        void UpdateProfile(string username, string name, string email, string phone);

        void ChangePassword(string username, string currentPassword, string newPassword, string confirmPassword);

        void SaveNotificationSettings(string username, AdminNotificationSettings settings);
    }
}
