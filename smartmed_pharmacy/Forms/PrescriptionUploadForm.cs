using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Repositories;
using smartmed_pharmacy.Services;

namespace smartmed_pharmacy.Forms
{
    /// <summary>
    /// Form 08 - Prescription Upload page (green/white SmartMed theme).
    /// OOP - Encapsulation: private fields keep username, image path, and services inside this form.
    /// </summary>
    public partial class PrescriptionUploadForm : Form
    {
        // OOP - Encapsulation: logged-in customer username
        private readonly string loggedInUsername;

        // OOP - Abstraction: prescription operations use interface, not implementation details
        private readonly IPrescriptionService prescriptionService;
        private readonly ICustomerRepository customerRepository;

        // OOP - Encapsulation: selected prescription image path before submit
        private string selectedImagePath;

        public PrescriptionUploadForm(string username)
        {
            InitializeComponent();
            loggedInUsername = username;

            // OOP - Polymorphism: PrescriptionService implements IPrescriptionService
            prescriptionService = PharmacyDataStore.PrescriptionService;
            customerRepository = PharmacyDataStore.CustomerRepository;
            ApplyTheme();
        }

        private void PrescriptionUploadForm_Load(object sender, EventArgs e)
        {
            LoadSideLogo();
            ResetImagePreview();
            LoadPreviousUploads();
            htmlHeaderCustomer.Text = GetCustomerDisplayName() + " ðŸ‘¤";
            SetActiveSideNav(btnNavPrescription);
        }

        private void LoadSideLogo()
        {
            PharmacyLogoHelper.ApplySideNavLogo(picSideLogo, ThemeColors.DarkGreen, htmlSideBrand, htmlSideSub);
        }

        private void ApplyTheme()
        {
            pnlHeader.FillColor = ThemeColors.DarkGreen;
            pnlSideNav.FillColor = ThemeColors.DarkGreen;
            pnlMain.FillColor = ThemeColors.LightGreen;
            pnlUploadCard.FillColor = ThemeColors.White;
            pnlImagePreview.FillColor = ThemeColors.LightGreen;
            pnlPreviousUploads.FillColor = ThemeColors.White;
            pnlSideDivider.FillColor = ThemeColors.LogoInner;

            htmlHeaderTitle.ForeColor = ThemeColors.White;
            htmlHeaderCustomer.ForeColor = ThemeColors.White;
            htmlSideBrand.ForeColor = ThemeColors.White;
            htmlSideSub.ForeColor = ThemeColors.InputBorder;

            lblFormTitle.ForeColor = ThemeColors.DarkGreen;
            lblUploadSectionTitle.ForeColor = ThemeColors.DarkGreen;
            lblNoImage.ForeColor = ThemeColors.TextMuted;
            lblDoctorName.ForeColor = ThemeColors.DarkGreen;
            lblPrescriptionNote.ForeColor = ThemeColors.DarkGreen;
            lblRequiredMedicine.ForeColor = ThemeColors.DarkGreen;
            lblPreviousUploadsTitle.ForeColor = ThemeColors.DarkGreen;

            StyleContentLabel(lblFormTitle);
            StyleContentLabel(lblUploadSectionTitle);
            StyleContentLabel(lblPreviousUploadsTitle);

            SmartMedFormTheme.StyleSideNavButton(btnNavDashboard);
            SmartMedFormTheme.StyleSideNavButton(btnNavMedicines);
            SmartMedFormTheme.StyleSideNavButton(btnNavCart);
            SmartMedFormTheme.StyleSideNavButton(btnNavOrders);
            SmartMedFormTheme.StyleSideNavActiveButton(btnNavPrescription);
            SmartMedFormTheme.StyleSideNavButton(btnNavProfile);
            SmartMedFormTheme.StyleSideNavButton(btnNavOffers);
            SmartMedFormTheme.StyleSideNavButton(btnNavHistory);
            SmartMedFormTheme.StyleSideLogoutButton(btnNavLogout);

            SmartMedFormTheme.StyleTopNavButton(btnBackToDashboard);
            SmartMedFormTheme.StyleTopNavButton(btnChooseImage);
            SmartMedFormTheme.StylePrimaryButton(btnSubmitPrescription);

            StyleTextBox(txtDoctorName);
            StyleTextBox(txtPrescriptionNote);
            StyleTextBox(txtRequiredMedicine);
            StyleListBox();
        }

        private void StyleListBox()
        {
            lstPreviousUploads.BackColor = ThemeColors.White;
            lstPreviousUploads.ForeColor = ThemeColors.TextDark;
            lstPreviousUploads.BorderStyle = BorderStyle.None;
            lstPreviousUploads.Font = new Font("Segoe UI", 10F);
        }


        private void LoadPreviousUploads()
        {
            Customer customer = customerRepository.ReadByUsername(loggedInUsername);
            int customerId = customer != null ? customer.Id : 1;

            prescriptionService.EnsureDemoPrescriptions(customerId);

            List<Prescription> prescriptions = prescriptionService.GetPrescriptionsByCustomerId(customerId);
            lstPreviousUploads.Items.Clear();

            foreach (Prescription prescription in prescriptions)
            {
                lstPreviousUploads.Items.Add(prescription.PreviousUploadLine);
            }
        }

        private void ResetImagePreview()
        {
            selectedImagePath = null;

            if (picPrescription.Image != null)
            {
                picPrescription.Image.Dispose();
                picPrescription.Image = null;
            }

            lblNoImage.Visible = true;
            lblNoImage.BringToFront();
            lblNoImage.Text = "ðŸ“· IMAGE PREVIEW\r\n\r\nNo Image Selected";
        }

        private void ClearInputFields()
        {
            txtDoctorName.Clear();
            txtPrescriptionNote.Clear();
            txtRequiredMedicine.Clear();
            ResetImagePreview();
        }

        private string GetCustomerDisplayName()
        {
            Customer customer = customerRepository.ReadByUsername(loggedInUsername);
            return customer != null && !string.IsNullOrWhiteSpace(customer.FullName)
                ? customer.FullName
                : loggedInUsername;
        }

        private void SetActiveSideNav(Guna2Button activeButton)
        {
            SmartMedFormTheme.StyleSideNavButton(btnNavDashboard);
            SmartMedFormTheme.StyleSideNavButton(btnNavMedicines);
            SmartMedFormTheme.StyleSideNavButton(btnNavCart);
            SmartMedFormTheme.StyleSideNavButton(btnNavOrders);
            SmartMedFormTheme.StyleSideNavButton(btnNavPrescription);
            SmartMedFormTheme.StyleSideNavButton(btnNavProfile);
            SmartMedFormTheme.StyleSideNavButton(btnNavOffers);
            SmartMedFormTheme.StyleSideNavButton(btnNavHistory);
            SmartMedFormTheme.StyleSideNavActiveButton(activeButton);
        }

        private void ShowComingSoon(string pageName)
        {
            MessageBox.Show(
                pageName + " page will open in the next form.",
                "SmartMed Pharmacy",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private static void StyleContentLabel(Label label)
        {
            label.BackColor = ThemeColors.LightGreen;
            label.ForeColor = ThemeColors.DarkGreen;
        }

        private static void StyleTextBox(Guna2TextBox textBox)
        {
            textBox.BorderColor = ThemeColors.InputBorder;
            textBox.FocusedState.BorderColor = ThemeColors.PrimaryGreen;
            textBox.ForeColor = ThemeColors.TextDark;
            textBox.Font = new Font("Segoe UI", 10F);
        }

        private void LoadSelectedImage(string filePath)
        {
            if (picPrescription.Image != null)
            {
                picPrescription.Image.Dispose();
            }

            using (FileStream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                picPrescription.Image = Image.FromStream(stream);
            }

            picPrescription.SizeMode = PictureBoxSizeMode.Zoom;
            lblNoImage.Visible = false;
            picPrescription.BringToFront();
            selectedImagePath = filePath;
        }

        // OOP - Encapsulation: returns customer to dashboard
        private void btnBackToDashboard_Click(object sender, EventArgs e)
        {
            Close();
        }

        // OOP - Abstraction: opens file explorer for prescription image selection
        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Choose Prescription Image";
                dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    LoadSelectedImage(dialog.FileName);
                }
            }
        }

        // OOP - Polymorphism: submit uses IPrescriptionService to save and queue admin review
        private void btnSubmitPrescription_Click(object sender, EventArgs e)
        {
            try
            {
                Customer customer = customerRepository.ReadByUsername(loggedInUsername);

                if (customer == null)
                {
                    throw new InvalidOperationException("Customer profile not found. Please register first.");
                }

                Prescription prescription = new Prescription
                {
                    CustomerId = customer.Id,
                    DoctorName = txtDoctorName.Text.Trim(),
                    Note = txtPrescriptionNote.Text.Trim(),
                    RequiredMedicine = txtRequiredMedicine.Text.Trim()
                };

                Prescription saved = prescriptionService.SubmitPrescription(prescription, selectedImagePath);

                MessageBox.Show(
                    "Prescription " + saved.DisplayId + " submitted successfully.\n" +
                    "Status: Pending Review\n\n" +
                    "Admin will review your prescription soon.",
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearInputFields();
                LoadPreviousUploads();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavDashboard);
            Close();
        }

        private void btnNavMedicines_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavMedicines);
            Close();
            using (MedicineStoreForm medicineStoreForm = new MedicineStoreForm(loggedInUsername))
            {
                medicineStoreForm.ShowDialog();
            }
        }

        private void btnNavCart_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavCart);
            Close();
            using (CustomerCartForm cartForm = new CustomerCartForm(loggedInUsername))
            {
                cartForm.ShowDialog();
            }
        }

        private void btnNavOrders_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavOrders);
            Close();
            using (CustomerOrdersForm ordersForm = new CustomerOrdersForm(loggedInUsername))
            {
                ordersForm.ShowDialog();
            }
        }

        private void btnNavPrescription_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavPrescription);
        }

        private void btnNavProfile_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavProfile);
            Close();
            using (CustomerProfileForm profileForm = new CustomerProfileForm(loggedInUsername))
            {
                profileForm.ShowDialog();
            }
        }

        private void btnNavOffers_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavOffers);
            Close();
            using (OffersDiscountsForm offersForm = new OffersDiscountsForm(loggedInUsername))
            {
                offersForm.ShowDialog();
            }
        }

        private void btnNavHistory_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavHistory);
            Close();
            using (CustomerOrderHistoryForm historyForm = new CustomerOrderHistoryForm(loggedInUsername))
            {
                historyForm.ShowDialog();
            }
        }

        private void btnNavLogout_Click(object sender, EventArgs e)
        {
            CustomerNavigationHelper.Logout(this);
        }
    }
}
