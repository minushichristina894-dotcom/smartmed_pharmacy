using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using smartmed_pharmacy.Controls;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Services;

namespace smartmed_pharmacy.Forms
{
    /// <summary>
    /// Form 05 - Customer Medicine Store (sidebar + category chips + medicine cards).
    /// OOP - Encapsulation: private fields keep username, filters, and service inside this form.
    /// </summary>
    public partial class MedicineStoreForm : Form
    {
        // OOP - Encapsulation: logged-in customer username
        private readonly string loggedInUsername;

        // OOP - Abstraction: medicine operations use interface, not implementation details
        private readonly IMedicineStoreService medicineStoreService;

        // OOP - Encapsulation: active category chip filter (null = show all)
        private string activeCategoryFilter;

        // OOP - Encapsulation: optional medicine name to focus when opened from Offers page
        private readonly string focusMedicineName;

        // OOP - Encapsulation: category chip buttons for quick filtering
        private readonly Dictionary<string, Guna2Button> categoryChipButtons =
            new Dictionary<string, Guna2Button>(StringComparer.OrdinalIgnoreCase);

        public MedicineStoreForm(string username)
            : this(username, null)
        {
        }

        public MedicineStoreForm(string username, string medicineNameToFocus)
        {
            InitializeComponent();
            loggedInUsername = username;
            focusMedicineName = medicineNameToFocus;

            // OOP - Polymorphism: MedicineStoreService implements IMedicineStoreService
            medicineStoreService = PharmacyDataStore.MedicineStoreService;
            RegisterCategoryChips();
            ApplyTheme();
        }

        private void RegisterCategoryChips()
        {
            categoryChipButtons["Pain Relief"] = btnCatPainRelief;
            categoryChipButtons["Vitamin"] = btnCatVitamin;
            categoryChipButtons["Fever"] = btnCatFever;
            categoryChipButtons["Cold"] = btnCatCold;
        }

        private void MedicineStoreForm_Load(object sender, EventArgs e)
        {
            BindCategories();
            txtPriceRange.Text = "0 - 5000";
            BindSpecialOffers();

            if (!string.IsNullOrWhiteSpace(focusMedicineName))
            {
                txtSearchMedicine.Text = focusMedicineName;
            }

            BindMedicines();
            SetActiveSideNav(btnNavMedicines);
        }

        /// <summary>Applies SmartMed green/white theme to panels and all buttons.</summary>
        private void ApplyTheme()
        {
            pnlSideNav.FillColor = ThemeColors.DarkGreen;
            pnlMain.FillColor = ThemeColors.LightGreen;
            pnlFilters.FillColor = ThemeColors.White;
            pnlOffers.FillColor = ThemeColors.LightGreen;
            pnlDivider.FillColor = ThemeColors.InputBorder;

            lblFormTitle.ForeColor = ThemeColors.DarkGreen;
            lblCategoriesTitle.ForeColor = ThemeColors.DarkGreen;
            lblAvailableMedicines.ForeColor = ThemeColors.DarkGreen;
            lblOffersTitle.ForeColor = ThemeColors.DarkGreen;
            lblOffer1.ForeColor = ThemeColors.TextDark;
            lblOffer2.ForeColor = ThemeColors.TextDark;

            StyleContentLabel(lblSearchMedicine);
            StyleContentLabel(lblCategoryFilter);
            StyleContentLabel(lblPriceFilter);
            StyleContentLabel(lblCategoriesTitle);
            StyleContentLabel(lblAvailableMedicines);
            StyleContentLabel(lblFormTitle);
            StyleContentLabel(lblOffersTitle);
            StyleContentLabel(lblOffer1);
            StyleContentLabel(lblOffer2);

            SmartMedFormTheme.StyleSideNavButton(btnNavDashboard);
            SmartMedFormTheme.StyleSideNavActiveButton(btnNavMedicines);
            SmartMedFormTheme.StyleSideNavButton(btnNavCart);
            SmartMedFormTheme.StyleSideNavButton(btnNavOrders);
            SmartMedFormTheme.StyleSideNavButton(btnNavPrescription);
            SmartMedFormTheme.StyleSideNavButton(btnNavProfile);
            SmartMedFormTheme.StyleSideNavButton(btnNavOffers);
            SmartMedFormTheme.StyleSideNavButton(btnNavHistory);
            SmartMedFormTheme.StyleSideLogoutButton(btnNavLogout);

            SmartMedFormTheme.StyleTopNavButton(btnBackToDashboard);
            SmartMedFormTheme.StylePrimaryButton(btnSearch);
            StyleCategoryChips();

            StyleTextBox(txtSearchMedicine);
            StyleTextBox(txtPriceRange);
            StyleComboBox(cmbCategory);
        }

        private void StyleCategoryChips()
        {
            foreach (KeyValuePair<string, Guna2Button> chip in categoryChipButtons)
            {
                if (string.Equals(chip.Key, activeCategoryFilter, StringComparison.OrdinalIgnoreCase))
                {
                    SmartMedFormTheme.StyleCategoryChipActiveButton(chip.Value);
                }
                else
                {
                    SmartMedFormTheme.StyleCategoryChipButton(chip.Value);
                }
            }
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

        private static void StyleComboBox(Guna2ComboBox comboBox)
        {
            comboBox.BorderColor = ThemeColors.InputBorder;
            comboBox.FocusedColor = ThemeColors.PrimaryGreen;
            comboBox.ForeColor = ThemeColors.TextDark;
            comboBox.Font = new Font("Segoe UI", 10F);
        }

        private void BindCategories()
        {
            List<string> categories = medicineStoreService.GetCategories();
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("All");
            foreach (string category in categories)
            {
                cmbCategory.Items.Add(category);
            }
            cmbCategory.SelectedIndex = 0;
        }

        private void BindSpecialOffers()
        {
            List<string> offers = medicineStoreService.GetSpecialOffers();
            lblOffer1.Text = offers.Count > 0 ? offers[0] : string.Empty;
            lblOffer2.Text = offers.Count > 1 ? offers[1] : string.Empty;
        }

        private void BindMedicines()
        {
            ParsePriceRange(txtPriceRange.Text, out decimal? minPrice, out decimal? maxPrice);

            string category = activeCategoryFilter;
            if (string.IsNullOrWhiteSpace(category))
            {
                category = cmbCategory.SelectedItem?.ToString() ?? "All";
            }

            List<MedicineItem> medicines = medicineStoreService.SearchMedicines(
                txtSearchMedicine.Text,
                category,
                minPrice,
                maxPrice);

            flpMedicineCards.SuspendLayout();
            flpMedicineCards.Controls.Clear();

            if (medicines.Count == 0)
            {
                flpMedicineCards.ResumeLayout();
                MessageBox.Show(
                    "No medicines found for the selected filters.",
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            for (int i = 0; i < medicines.Count; i++)
            {
                // OOP - Inheritance: MedicineItem is passed into reusable card control
                MedicineCardControl card = new MedicineCardControl();
                card.BindMedicine(medicines[i], showExpiryWarning: i == 0);
                card.AddToCart += MedicineCard_AddToCart;
                flpMedicineCards.Controls.Add(card);
            }

            flpMedicineCards.ResumeLayout();
        }

        private void MedicineCard_AddToCart(object sender, MedicineCartEventArgs e)
        {
            // OOP - Abstraction: add to cart through ICartService
            PharmacyDataStore.CartService.AddItem(loggedInUsername, e);

            MessageBox.Show(
                e.Medicine.Name + " (" + e.PriceOption.OptionName + ") x " + e.Quantity +
                " added to cart.\nTotal: Rs." + e.TotalPrice.ToString("0.##"),
                "SmartMed Pharmacy",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private static void ParsePriceRange(string text, out decimal? minPrice, out decimal? maxPrice)
        {
            minPrice = null;
            maxPrice = null;

            if (string.IsNullOrWhiteSpace(text))
            {
                return;
            }

            string[] parts = text.Replace(" ", string.Empty).Split('-');
            if (parts.Length == 2)
            {
                if (decimal.TryParse(parts[0].Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal min))
                {
                    minPrice = min;
                }

                if (decimal.TryParse(parts[1].Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal max))
                {
                    maxPrice = max;
                }
            }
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

        private void SetActiveCategoryChip(string category)
        {
            if (string.Equals(activeCategoryFilter, category, StringComparison.OrdinalIgnoreCase))
            {
                activeCategoryFilter = null;
                cmbCategory.SelectedIndex = 0;
            }
            else
            {
                activeCategoryFilter = category;
                int index = cmbCategory.Items.IndexOf(category);
                if (index >= 0)
                {
                    cmbCategory.SelectedIndex = index;
                }
            }

            StyleCategoryChips();
            BindMedicines();
        }

        private void ShowComingSoon(string pageName)
        {
            MessageBox.Show(
                pageName + " page will open in the next form.",
                "SmartMed Pharmacy",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // --- Content buttons (handlers wired in Designer) ---

        // OOP - Encapsulation: closes this form and returns to dashboard
        private void btnBackToDashboard_Click(object sender, EventArgs e)
        {
            Close();
        }

        // OOP - Abstraction: search uses IMedicineStoreService, not raw data access
        private void btnSearch_Click(object sender, EventArgs e)
        {
            activeCategoryFilter = null;
            StyleCategoryChips();
            BindMedicines();
        }

        // OOP - Polymorphism: each chip filters MedicineItem list by category
        private void btnCatPainRelief_Click(object sender, EventArgs e)
        {
            SetActiveCategoryChip("Pain Relief");
        }

        private void btnCatVitamin_Click(object sender, EventArgs e)
        {
            SetActiveCategoryChip("Vitamin");
        }

        private void btnCatFever_Click(object sender, EventArgs e)
        {
            SetActiveCategoryChip("Fever");
        }

        private void btnCatCold_Click(object sender, EventArgs e)
        {
            SetActiveCategoryChip("Cold");
        }

        // --- Sidebar navigation buttons (handlers wired in Designer) ---

        // OOP - Inheritance: navigates back to CustomerDashboardForm (Form 04)
        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavDashboard);
            Close();
        }

        private void btnNavMedicines_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavMedicines);
        }

        private void btnNavCart_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavCart);
            OpenCustomerCart();
        }

        private void btnNavOrders_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavOrders);
            OpenCustomerOrders();
        }

        private void btnNavPrescription_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavPrescription);
            OpenPrescriptionUpload();
        }

        private void btnNavProfile_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavProfile);
            OpenCustomerProfile();
        }

        private void btnNavOffers_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavOffers);
            OpenOffersDiscounts();
        }

        private void btnNavHistory_Click(object sender, EventArgs e)
        {
            SetActiveSideNav(btnNavHistory);
            OpenOrderHistory();
        }

        private void btnNavLogout_Click(object sender, EventArgs e)
        {
            CustomerNavigationHelper.Logout(this);
        }

        private void OpenCustomerCart()
        {
            using (CustomerCartForm cartForm = new CustomerCartForm(loggedInUsername))
            {
                cartForm.ShowDialog();
            }
        }

        private void OpenCustomerOrders()
        {
            using (CustomerOrdersForm ordersForm = new CustomerOrdersForm(loggedInUsername))
            {
                ordersForm.ShowDialog();
            }
        }

        private void OpenPrescriptionUpload()
        {
            using (PrescriptionUploadForm prescriptionForm = new PrescriptionUploadForm(loggedInUsername))
            {
                prescriptionForm.ShowDialog();
            }
        }

        private void OpenCustomerProfile()
        {
            using (CustomerProfileForm profileForm = new CustomerProfileForm(loggedInUsername))
            {
                profileForm.ShowDialog();
            }
        }

        private void OpenOffersDiscounts()
        {
            using (OffersDiscountsForm offersForm = new OffersDiscountsForm(loggedInUsername))
            {
                offersForm.ShowDialog();
            }
        }

        private void OpenOrderHistory()
        {
            using (CustomerOrderHistoryForm historyForm = new CustomerOrderHistoryForm(loggedInUsername))
            {
                historyForm.ShowDialog();
            }
        }
    }
}
