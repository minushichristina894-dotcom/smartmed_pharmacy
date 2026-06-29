using System;
using System.Drawing;
using System.Windows.Forms;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Services;

namespace smartmed_pharmacy.Forms
{
    /// <summary>
    /// Form 01 - SmartMed Pharmacy Login Page.
    /// </summary>
    public partial class LoginForm : Form
    {
        private readonly AuthenticationService authService;

        public LoginForm()
        {
            InitializeComponent();
            authService = new AuthenticationService();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            ApplyThemeAndLayout();
            LoadPharmacyLogo();
            LoadLoginRoles();
        }

        /// <summary>
        /// Sets colors and centers the login layout.
        /// </summary>
        private void ApplyThemeAndLayout()
        {
            htmlSmartMed.ForeColor = Color.White;
            htmlPharmacy.ForeColor = Color.White;

            SetWhiteCardLabel(lblUserLogin);
            SetWhiteCardLabel(lblUsername);
            SetWhiteCardLabel(lblPassword);
            SetWhiteCardLabel(lblLoginAs);
            SetWhiteCardLabel(lblCustomerRegistrationOnly);
            lblTagline1.BackColor = ThemeColors.White;

            StyleTextBox(txtUsername);
            StyleTextBox(txtPassword);
            StyleComboBox(cmbLoginAs);

            CenterLoginCard();
            CenterBrandPanel();
        }

        private void LoadPharmacyLogo()
        {
            Image logo = PharmacyLogoHelper.LoadPharmacyLogo();
            picPharmacyLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picPharmacyLogo.BackColor = ThemeColors.DarkGreen;

            if (logo != null)
            {
                picPharmacyLogo.Image = logo;
                picPharmacyLogo.Visible = true;
            }
            else
            {
                picPharmacyLogo.Visible = false;
            }
        }

        private void LoadLoginRoles()
        {
            cmbLoginAs.Items.Clear();
            cmbLoginAs.Items.Add("Customer");
            cmbLoginAs.Items.Add("Admin");
            cmbLoginAs.Items.Add("Super Admin");
            cmbLoginAs.SelectedIndex = 0;
            UpdateRegisterVisibility();
        }

        private static void SetWhiteCardLabel(Label label)
        {
            label.BackColor = ThemeColors.White;
        }

        private static void StyleTextBox(Guna.UI2.WinForms.Guna2TextBox textBox)
        {
            textBox.FillColor = ThemeColors.White;
            textBox.BorderColor = ThemeColors.InputBorder;
            textBox.FocusedState.BorderColor = ThemeColors.PrimaryGreen;
            textBox.HoverState.BorderColor = ThemeColors.AccentGreen;
        }

        private static void StyleComboBox(Guna.UI2.WinForms.Guna2ComboBox comboBox)
        {
            comboBox.FillColor = ThemeColors.White;
            comboBox.BorderColor = ThemeColors.InputBorder;
            comboBox.FocusedState.BorderColor = ThemeColors.PrimaryGreen;
            comboBox.FocusedColor = ThemeColors.LightGreen;
        }

        private void CenterLoginCard()
        {
            pnlLoginCard.Left = Math.Max(15, (pnlRightArea.ClientSize.Width - pnlLoginCard.Width) / 2);
            pnlLoginCard.Top = Math.Max(15, (pnlRightArea.ClientSize.Height - pnlLoginCard.Height) / 2);
        }

        private void CenterBrandPanel()
        {
            pnlBrandInner.Left = (pnlLeftBrand.ClientSize.Width - pnlBrandInner.Width) / 2;
            pnlBrandInner.Top = (pnlLeftBrand.ClientSize.Height - pnlBrandInner.Height) / 2;
        }

        private void pnlRightArea_Resize(object sender, EventArgs e)
        {
            CenterLoginCard();
        }

        private void pnlLeftBrand_Resize(object sender, EventArgs e)
        {
            CenterBrandPanel();
        }

        private UserRole GetSelectedRole()
        {
            string role = cmbLoginAs.SelectedItem.ToString();

            if (role == "Admin")
            {
                return UserRole.Admin;
            }

            if (role == "Super Admin")
            {
                return UserRole.SuperAdmin;
            }

            return UserRole.Customer;
        }

        private void UpdateRegisterVisibility()
        {
            if (cmbLoginAs.SelectedItem == null)
            {
                return;
            }

            bool isCustomer = cmbLoginAs.SelectedItem.ToString() == "Customer";
            btnRegister.Visible = isCustomer;
            lblCustomerRegistrationOnly.Visible = isCustomer;
        }

        private void cmbLoginAs_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateRegisterVisibility();
        }

        /// <summary>
        /// LOGIN button click - validate username, password, and role.
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                UserRole role = GetSelectedRole();
                UserAccount user = authService.Authenticate(txtUsername.Text, txtPassword.Text, role);

                if (role == UserRole.Customer)
                {
                    OpenCustomerDashboard(user.Username);
                    return;
                }

                if (role == UserRole.SuperAdmin)
                {
                    OpenSuperAdminDashboard(user.Username);
                    return;
                }

                OpenAdminDashboard(user.Username, role);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Opens Form 04 (Customer Dashboard) and returns to login after logout.
        /// </summary>
        private void OpenCustomerDashboard(string username)
        {
            Hide();

            CustomerDashboardForm dashboardForm = new CustomerDashboardForm(username);
            dashboardForm.StartPosition = FormStartPosition.CenterScreen;
            dashboardForm.FormClosed += CustomerDashboardForm_FormClosed;
            dashboardForm.Show();
        }

        private void CustomerDashboardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            CustomerDashboardForm dashboardForm = sender as CustomerDashboardForm;
            if (dashboardForm != null)
            {
                dashboardForm.FormClosed -= CustomerDashboardForm_FormClosed;
                dashboardForm.Dispose();
            }

            ShowAfterCustomerLogout();
        }

        /// <summary>Opens Form 12 (Admin Dashboard) and returns to login after logout.</summary>
        private void OpenAdminDashboard(string username, UserRole role)
        {
            Hide();

            AdminDashboardForm adminForm = new AdminDashboardForm(username, role);
            adminForm.StartPosition = FormStartPosition.CenterScreen;
            adminForm.FormClosed += AdminDashboardForm_FormClosed;
            adminForm.Show();
        }

        private void AdminDashboardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            AdminDashboardForm adminForm = sender as AdminDashboardForm;
            if (adminForm != null)
            {
                adminForm.FormClosed -= AdminDashboardForm_FormClosed;
                adminForm.Dispose();
            }

            ReturnToLogin();
        }

        /// <summary>Opens Form 18 (Super Admin Dashboard) and returns to login after logout.</summary>
        private void OpenSuperAdminDashboard(string username)
        {
            Hide();

            SuperAdminDashboardForm superAdminForm = new SuperAdminDashboardForm(username);
            superAdminForm.StartPosition = FormStartPosition.CenterScreen;
            superAdminForm.FormClosed += SuperAdminDashboardForm_FormClosed;
            superAdminForm.Show();
        }

        private void SuperAdminDashboardForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            SuperAdminDashboardForm superAdminForm = sender as SuperAdminDashboardForm;
            if (superAdminForm != null)
            {
                superAdminForm.FormClosed -= SuperAdminDashboardForm_FormClosed;
                superAdminForm.Dispose();
            }

            ReturnToLogin();
        }

        private void ReturnToLogin()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            cmbLoginAs.SelectedIndex = 0;
            txtUsername.Focus();
            Show();
            Activate();
        }

        /// <summary>Shows login page after customer logout from any customer screen.</summary>
        public void ShowAfterCustomerLogout()
        {
            ReturnToLogin();
        }

        /// <summary>
        /// REGISTER button - open Form 02 (Customer Registration).
        /// </summary>
        private void btnRegister_Click(object sender, EventArgs e)
        {
            Hide();

            using (CustomerRegistrationForm registrationForm = new CustomerRegistrationForm())
            {
                registrationForm.ShowDialog();
            }

            Show();
            Activate();
        }

        /// <summary>
        /// Forgot Password link - open Form 03 (Forgot Password).
        /// </summary>
        private void btnForgotPassword_Click(object sender, EventArgs e)
        {
            Hide();

            using (ForgotPasswordForm forgotPasswordForm = new ForgotPasswordForm())
            {
                forgotPasswordForm.ShowDialog();
            }

            Show();
            Activate();
        }
    }
}
