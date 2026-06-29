using System.Linq;
using System.Windows.Forms;
using smartmed_pharmacy.Forms;

namespace smartmed_pharmacy.Helpers
{
    /// <summary>
    /// OOP - Abstraction: shared customer logout and session cleanup.
    /// </summary>
    public static class CustomerNavigationHelper
    {
        public static void Logout(Form currentForm)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "SmartMed Pharmacy",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            if (currentForm != null && !(currentForm is CustomerDashboardForm))
            {
                currentForm.Close();
            }

            CustomerDashboardForm dashboard = Application.OpenForms
                .OfType<CustomerDashboardForm>()
                .FirstOrDefault();

            if (dashboard != null)
            {
                dashboard.Close();
                return;
            }

            LoginForm loginForm = Application.OpenForms
                .OfType<LoginForm>()
                .FirstOrDefault();

            loginForm?.ShowAfterCustomerLogout();
        }
    }
}
