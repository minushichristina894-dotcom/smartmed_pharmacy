using System;
using System.Windows.Forms;
using smartmed_pharmacy.Data;
using smartmed_pharmacy.Forms;

namespace smartmed_pharmacy
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                if (!DatabaseHelper.TestConnection())
                {
                    MessageBox.Show(
                        "Cannot connect to SQL Server (MSI).\n\n" +
                        "Database: SmartMedPharmacy\n\n" +
                        "Please make sure SQL Server is running and the database exists.",
                        "Database Connection Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Cannot connect to SQL Server (MSI).\n\n" + ex.Message,
                    "Database Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}
