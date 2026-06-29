using System.Windows.Forms;
using smartmed_pharmacy.Forms;
using smartmed_pharmacy.Models;

namespace smartmed_pharmacy.Helpers
{
    /// <summary>
    /// OOP - Abstraction: routes dashboard navigation based on admin role.
    /// </summary>
    public static class AdminNavigationHelper
    {
        public static void OpenDashboard(Form currentForm, string username, UserRole role)
        {
            currentForm.Close();

            if (role == UserRole.SuperAdmin)
            {
                using (SuperAdminDashboardForm dashboardForm = new SuperAdminDashboardForm(username))
                {
                    dashboardForm.ShowDialog();
                }

                return;
            }

            using (AdminDashboardForm dashboardForm = new AdminDashboardForm(username, role))
            {
                dashboardForm.ShowDialog();
            }
        }
    }
}
