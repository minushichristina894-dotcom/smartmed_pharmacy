using System.Windows.Forms;
using smartmed_pharmacy.Forms;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Helpers
{
    /// <summary>
    /// OOP - Abstraction: routes super-admin sidebar navigation between forms.
    /// </summary>
    public static class SuperAdminNavigationHelper
    {
        public static void OpenDashboard(Form currentForm, string username)
        {
            currentForm.Close();
            using (SuperAdminDashboardForm dashboardForm = new SuperAdminDashboardForm(username))
            {
                dashboardForm.ShowDialog();
            }
        }

        public static void OpenManageAdmins(Form currentForm, string username)
        {
            currentForm.Close();
            using (SuperAdminManageAdminsForm manageForm = new SuperAdminManageAdminsForm(username))
            {
                manageForm.ShowDialog();
            }
        }

        public static void OpenReports(Form currentForm, string username)
        {
            currentForm.Close();
            using (SuperAdminReportsForm reportsForm = new SuperAdminReportsForm(username))
            {
                reportsForm.ShowDialog();
            }
        }

        public static void OpenSettings(Form currentForm, string username)
        {
            currentForm.Close();
            using (SuperAdminSettingsForm settingsForm = new SuperAdminSettingsForm(username))
            {
                settingsForm.ShowDialog();
            }
        }
    }
}
