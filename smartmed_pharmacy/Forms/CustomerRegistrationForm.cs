using System;
using System.Drawing;
using System.Windows.Forms;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Services;

namespace smartmed_pharmacy.Forms
{
    /// <summary>
    /// Form 02 - SmartMed Pharmacy Customer Registration Page.
    /// OOP: uses CustomerService for CRUD business logic.
    /// </summary>
    public partial class CustomerRegistrationForm : Form
    {
        // OOP - Dependency: service layer handles Create, Read, Update, Delete
        private readonly CustomerService customerService;

        public CustomerRegistrationForm()
        {
            InitializeComponent();
            customerService = new CustomerService(PharmacyDataStore.CustomerRepository);
        }

        private void CustomerRegistrationForm_Load(object sender, EventArgs e)
        {
            ApplyThemeAndLayout();
            LoadPharmacyLogo();
        }

        /// <summary>
        /// Applies dark green and white theme to match Form 01 (Login).
        /// </summary>
        private void ApplyThemeAndLayout()
        {
            htmlSmartMed.ForeColor = Color.White;
            htmlPharmacy.ForeColor = Color.White;

            SetWhiteCardLabel(lblCreateAccount);
            SetWhiteCardLabel(lblFullName);
            SetWhiteCardLabel(lblUsername);
            SetWhiteCardLabel(lblEmail);
            SetWhiteCardLabel(lblPhone);
            SetWhiteCardLabel(lblPassword);
            SetWhiteCardLabel(lblConfirmPassword);
            lblTagline1.BackColor = ThemeColors.White;
            lblTagline2.BackColor = ThemeColors.White;

            StyleTextBox(txtFullName);
            StyleTextBox(txtUsername);
            StyleTextBox(txtEmail);
            StyleTextBox(txtPhone);
            StyleTextBox(txtPassword);
            StyleTextBox(txtConfirmPassword);

            CenterRegistrationCard();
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

        private void CenterRegistrationCard()
        {
            pnlRegisterCard.Left = Math.Max(15, (pnlRightArea.ClientSize.Width - pnlRegisterCard.Width) / 2);
            pnlRegisterCard.Top = Math.Max(10, (pnlRightArea.ClientSize.Height - pnlRegisterCard.Height) / 2);
        }

        private void CenterBrandPanel()
        {
            pnlBrandInner.Left = (pnlLeftBrand.ClientSize.Width - pnlBrandInner.Width) / 2;
            pnlBrandInner.Top = (pnlLeftBrand.ClientSize.Height - pnlBrandInner.Height) / 2;
        }

        private void ClearRegistrationFields()
        {
            txtFullName.Clear();
            txtUsername.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            txtFullName.Focus();
        }

        private void pnlRightArea_Resize(object sender, EventArgs e)
        {
            CenterRegistrationCard();
        }

        private void pnlLeftBrand_Resize(object sender, EventArgs e)
        {
            CenterBrandPanel();
        }

        /// <summary>
        /// REGISTER button click - CREATE operation (add new customer).
        /// </summary>
        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                // CRUD - CREATE: save new customer using service layer
                Customer newCustomer = customerService.Register(
                    txtFullName.Text,
                    txtUsername.Text,
                    txtEmail.Text,
                    txtPhone.Text,
                    txtPassword.Text,
                    txtConfirmPassword.Text);

                MessageBox.Show(
                    "Account created and saved to database!\n\nWelcome, " + newCustomer.FullName +
                    ".\nYou can now login with your username.",
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearRegistrationFields();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// BACK TO LOGIN button click - return to login page.
        /// </summary>
        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
