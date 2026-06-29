using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Repositories;
using smartmed_pharmacy.Services;

namespace smartmed_pharmacy.Forms
{
    /// <summary>
    /// Form 06 - Customer Cart and Place Order page (green/white SmartMed theme).
    /// OOP - Encapsulation: private fields keep username, cart state, and services inside this form.
    /// </summary>
    public partial class CustomerCartForm : Form
    {
        // OOP - Encapsulation: logged-in customer username
        private readonly string loggedInUsername;

        // OOP - Abstraction: cart and order operations use interfaces
        private readonly ICartService cartService;
        private readonly IOrderService orderService;
        private readonly ICustomerRepository customerRepository;

        // OOP - Encapsulation: currently selected cart row id
        private Guid? selectedCartItemId;
        private bool suppressQtyEvent;

        public CustomerCartForm(string username)
        {
            InitializeComponent();
            loggedInUsername = username;

            // OOP - Polymorphism: shared services implement their interfaces
            cartService = PharmacyDataStore.CartService;
            orderService = PharmacyDataStore.OrderService;
            customerRepository = PharmacyDataStore.CustomerRepository;
            ApplyTheme();
        }

        private void CustomerCartForm_Load(object sender, EventArgs e)
        {
            LoadSideLogo();
            SetupCartGrid();
            BindPaymentMethods();
            cartService.EnsureDemoItems(loggedInUsername);
            RefreshCartPage();
            htmlHeaderCustomer.Text = GetCustomerDisplayName() + " ðŸ‘¤";
            SetActiveSideNav(btnNavCart);
        }

        private void SetupCartGrid()
        {
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();
            dgvCart.Columns.Add(BuildGridColumn("ColImage", "Image", "DisplayImage", 60));
            dgvCart.Columns.Add(BuildGridColumn("ColMedicine", "Medicine", "MedicineName", 150));
            dgvCart.Columns.Add(BuildGridColumn("ColType", "Type", "BuyType", 100));
            dgvCart.Columns.Add(BuildGridColumn("ColQty", "Qty", "Quantity", 60));
            dgvCart.Columns.Add(BuildGridColumn("ColPrice", "Price", "DisplayPrice", 90));
            dgvCart.Columns.Add(BuildHiddenColumn("ColId", "Id", "Id"));
        }

        private static DataGridViewTextBoxColumn BuildGridColumn(string name, string header, string dataProperty, int width)
        {
            return new DataGridViewTextBoxColumn
            {
                Name = name,
                HeaderText = header,
                DataPropertyName = dataProperty,
                Width = width,
                ReadOnly = true
            };
        }

        private static DataGridViewTextBoxColumn BuildHiddenColumn(string name, string header, string dataProperty)
        {
            DataGridViewTextBoxColumn column = BuildGridColumn(name, header, dataProperty, 0);
            column.Visible = false;
            return column;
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
            pnlCartPanel.FillColor = ThemeColors.White;
            pnlSummaryPanel.FillColor = ThemeColors.White;
            pnlCustomerPanel.FillColor = ThemeColors.White;
            pnlPaymentPanel.FillColor = ThemeColors.White;
            pnlSideDivider.FillColor = ThemeColors.LogoInner;

            htmlHeaderTitle.ForeColor = ThemeColors.White;
            htmlHeaderCustomer.ForeColor = ThemeColors.White;
            htmlSideBrand.ForeColor = ThemeColors.White;
            htmlSideSub.ForeColor = ThemeColors.InputBorder;
            lblFormTitle.ForeColor = ThemeColors.DarkGreen;
            lblCartItemsTitle.ForeColor = ThemeColors.DarkGreen;
            lblQtyUpdate.ForeColor = ThemeColors.DarkGreen;
            lblOrderSummaryTitle.ForeColor = ThemeColors.DarkGreen;
            lblCustomerDetailsTitle.ForeColor = ThemeColors.DarkGreen;
            lblPaymentMethod.ForeColor = ThemeColors.DarkGreen;
            lblTotalItemsTitle.ForeColor = ThemeColors.TextDark;
            lblSubTotalTitle.ForeColor = ThemeColors.TextDark;
            lblDiscountTitle.ForeColor = ThemeColors.TextDark;
            lblFinalTotalTitle.ForeColor = ThemeColors.DarkGreen;
            lblCustomerNameTitle.ForeColor = ThemeColors.TextDark;
            lblCustomerPhoneTitle.ForeColor = ThemeColors.TextDark;
            lblCustomerAddressTitle.ForeColor = ThemeColors.TextDark;
            lblTotalItemsValue.ForeColor = ThemeColors.TextDark;
            lblSubTotalValue.ForeColor = ThemeColors.TextDark;
            lblDiscountValue.ForeColor = ThemeColors.PrimaryGreen;
            lblFinalTotalValue.ForeColor = ThemeColors.DarkGreen;
            lblCustomerNameValue.ForeColor = ThemeColors.TextDark;
            lblCustomerPhoneValue.ForeColor = ThemeColors.TextDark;
            lblCustomerAddressValue.ForeColor = ThemeColors.TextDark;

            StyleContentLabel(lblFormTitle);
            StyleContentLabel(lblCartItemsTitle);
            StyleContentLabel(lblOrderSummaryTitle);
            StyleContentLabel(lblCustomerDetailsTitle);

            SmartMedFormTheme.StyleSideNavButton(btnNavDashboard);
            SmartMedFormTheme.StyleSideNavButton(btnNavMedicines);
            SmartMedFormTheme.StyleSideNavActiveButton(btnNavCart);
            SmartMedFormTheme.StyleSideNavButton(btnNavOrders);
            SmartMedFormTheme.StyleSideNavButton(btnNavPrescription);
            SmartMedFormTheme.StyleSideNavButton(btnNavProfile);
            SmartMedFormTheme.StyleSideNavButton(btnNavOffers);
            SmartMedFormTheme.StyleSideNavButton(btnNavHistory);
            SmartMedFormTheme.StyleSideLogoutButton(btnNavLogout);

            SmartMedFormTheme.StyleTopNavButton(btnBackToMedicines);
            SmartMedFormTheme.StyleTopNavButton(btnMinusQty);
            SmartMedFormTheme.StyleTopNavButton(btnPlusQty);
            SmartMedFormTheme.StyleTopNavButton(btnRemoveItem);
            SmartMedFormTheme.StyleTopNavButton(btnEditProfile);
            SmartMedFormTheme.StylePrimaryButton(btnPlaceOrder);

            StyleNumericUpDown(numQty);
            StyleComboBox(cmbPaymentMethod);
            StyleCartGrid();
        }

        private void StyleCartGrid()
        {
            dgvCart.BackgroundColor = ThemeColors.White;
            dgvCart.BorderStyle = BorderStyle.None;
            dgvCart.EnableHeadersVisualStyles = false;
            dgvCart.GridColor = ThemeColors.InputBorder;
            dgvCart.ThemeStyle.HeaderStyle.BackColor = ThemeColors.DarkGreen;
            dgvCart.ThemeStyle.HeaderStyle.ForeColor = ThemeColors.White;
            dgvCart.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            dgvCart.ThemeStyle.RowsStyle.BackColor = ThemeColors.White;
            dgvCart.ThemeStyle.RowsStyle.ForeColor = ThemeColors.TextDark;
            dgvCart.ThemeStyle.AlternatingRowsStyle.BackColor = ThemeColors.LightGreen;
            dgvCart.ThemeStyle.AlternatingRowsStyle.ForeColor = ThemeColors.TextDark;
        }


        private void RefreshCartPage()
        {
            BindCartGrid();
            BindOrderSummary();
            BindCustomerDetails();
            UpdateQuantityControls();
        }

        private void BindCartGrid()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = cartService.GetItems(loggedInUsername);

            if (dgvCart.Rows.Count > 0)
            {
                dgvCart.Rows[0].Selected = true;
            }
            else
            {
                selectedCartItemId = null;
            }
        }

        private void BindOrderSummary()
        {
            OrderSummary summary = cartService.GetOrderSummary(loggedInUsername);
            lblTotalItemsValue.Text = summary.TotalItems.ToString();
            lblSubTotalValue.Text = "Rs." + summary.SubTotal.ToString("0.##");
            lblDiscountValue.Text = "Rs." + summary.Discount.ToString("0.##") + " â­";
            lblFinalTotalValue.Text = "Rs." + summary.FinalTotal.ToString("0.##");
        }

        private void BindCustomerDetails()
        {
            Customer customer = customerRepository.ReadByUsername(loggedInUsername);

            if (customer == null)
            {
                lblCustomerNameValue.Text = GetCustomerDisplayName();
                lblCustomerPhoneValue.Text = "077xxxxxxx";
                lblCustomerAddressValue.Text = "Colombo";
                return;
            }

            lblCustomerNameValue.Text = customer.FullName;
            lblCustomerPhoneValue.Text = MaskPhone(customer.PhoneNumber);
            lblCustomerAddressValue.Text = string.IsNullOrWhiteSpace(customer.Address)
                ? "Colombo"
                : customer.Address;
        }

        private string GetCustomerDisplayName()
        {
            Customer customer = customerRepository.ReadByUsername(loggedInUsername);
            return customer != null && !string.IsNullOrWhiteSpace(customer.FullName)
                ? customer.FullName
                : loggedInUsername;
        }

        private static string MaskPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone) || phone.Length < 4)
            {
                return "077xxxxxxx";
            }

            return phone.Substring(0, 3) + new string('x', phone.Length - 3);
        }

        private void BindPaymentMethods()
        {
            cmbPaymentMethod.Items.Clear();
            cmbPaymentMethod.Items.Add("Cash On Delivery");
            cmbPaymentMethod.Items.Add("Card Payment");
            cmbPaymentMethod.SelectedIndex = 0;
        }

        private void UpdateQuantityControls()
        {
            CartItem selectedItem = GetSelectedCartItem();

            if (selectedItem == null)
            {
                numQty.Enabled = false;
                btnMinusQty.Enabled = false;
                btnPlusQty.Enabled = false;
                btnRemoveItem.Enabled = false;
                numQty.Value = 1;
                return;
            }

            selectedCartItemId = selectedItem.Id;
            numQty.Enabled = true;
            btnMinusQty.Enabled = true;
            btnPlusQty.Enabled = true;
            btnRemoveItem.Enabled = true;

            if ((decimal)selectedItem.Quantity != numQty.Value)
            {
                suppressQtyEvent = true;
                numQty.Value = selectedItem.Quantity;
                suppressQtyEvent = false;
            }
        }

        private CartItem GetSelectedCartItem()
        {
            if (dgvCart.CurrentRow == null)
            {
                return null;
            }

            return dgvCart.CurrentRow.DataBoundItem as CartItem;
        }

        private void ApplyQuantityChange(int quantity)
        {
            if (!selectedCartItemId.HasValue)
            {
                return;
            }

            cartService.UpdateQuantity(loggedInUsername, selectedCartItemId.Value, quantity);
            RefreshCartPage();

            SelectRowById(selectedCartItemId.Value);
        }

        private void SelectRowById(Guid itemId)
        {
            foreach (DataGridViewRow row in dgvCart.Rows)
            {
                CartItem item = row.DataBoundItem as CartItem;
                if (item != null && item.Id == itemId)
                {
                    row.Selected = true;
                    dgvCart.CurrentCell = row.Cells[0];
                    break;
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

        private static void StyleNumericUpDown(Guna2NumericUpDown numericUpDown)
        {
            numericUpDown.BorderColor = ThemeColors.InputBorder;
            numericUpDown.ForeColor = ThemeColors.TextDark;
            numericUpDown.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            numericUpDown.UpDownButtonFillColor = ThemeColors.PrimaryGreen;
            numericUpDown.UpDownButtonForeColor = ThemeColors.White;
        }

        private static void StyleComboBox(Guna2ComboBox comboBox)
        {
            comboBox.BorderColor = ThemeColors.InputBorder;
            comboBox.FocusedColor = ThemeColors.PrimaryGreen;
            comboBox.ForeColor = ThemeColors.TextDark;
            comboBox.Font = new Font("Segoe UI", 10F);
        }

        private void dgvCart_SelectionChanged(object sender, EventArgs e)
        {
            UpdateQuantityControls();
        }

        // OOP - Encapsulation: returns customer to Medicine Store page
        private void btnBackToMedicines_Click(object sender, EventArgs e)
        {
            Close();
        }

        // OOP - Abstraction: quantity update goes through ICartService
        private void btnMinusQty_Click(object sender, EventArgs e)
        {
            if (numQty.Value > 1)
            {
                numQty.Value--;
            }
        }

        private void btnPlusQty_Click(object sender, EventArgs e)
        {
            if (numQty.Value < 99)
            {
                numQty.Value++;
            }
        }

        private void numQty_ValueChanged(object sender, EventArgs e)
        {
            if (suppressQtyEvent || !selectedCartItemId.HasValue)
            {
                return;
            }

            ApplyQuantityChange((int)numQty.Value);
        }

        // OOP - Polymorphism: remove action uses cart service contract
        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (!selectedCartItemId.HasValue)
            {
                return;
            }

            cartService.RemoveItem(loggedInUsername, selectedCartItemId.Value);
            selectedCartItemId = null;
            RefreshCartPage();
        }

        // OOP - Abstraction: profile edit opens Customer Profile form
        private void btnEditProfile_Click(object sender, EventArgs e)
        {
            using (CustomerProfileForm profileForm = new CustomerProfileForm(loggedInUsername))
            {
                profileForm.ShowDialog();
            }

            BindCustomerDetails();
        }

        // OOP - Polymorphism: IOrderService saves order, clears cart, reduces stock
        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            try
            {
                string paymentMethod = cmbPaymentMethod.SelectedItem?.ToString() ?? "Cash On Delivery";
                PharmacyOrder order = orderService.PlaceOrder(loggedInUsername, paymentMethod);

                MessageBox.Show(
                    "Order #" + order.OrderId + " placed successfully!\n" +
                    "Payment: " + paymentMethod + "\n" +
                    "Final Total: Rs." + order.FinalTotal.ToString("0.##") + "\n\n" +
                    "Track your order from the Orders page.",
                    "SmartMed Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                RefreshCartPage();

                using (CustomerOrdersForm ordersForm = new CustomerOrdersForm(loggedInUsername))
                {
                    ordersForm.ShowDialog();
                }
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
            Close();
            using (PrescriptionUploadForm prescriptionForm = new PrescriptionUploadForm(loggedInUsername))
            {
                prescriptionForm.ShowDialog();
            }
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
