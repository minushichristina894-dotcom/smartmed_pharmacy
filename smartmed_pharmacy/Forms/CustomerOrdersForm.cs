using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Repositories;
using smartmed_pharmacy.Services;

namespace smartmed_pharmacy.Forms
{
    /// <summary>
    /// Form 07 - Customer Orders / Track Order page (green/white SmartMed theme).
    /// OOP - Encapsulation: private fields keep username, selected order, and services inside this form.
    /// </summary>
    public partial class CustomerOrdersForm : Form
    {
        // OOP - Encapsulation: logged-in customer username
        private readonly string loggedInUsername;

        // OOP - Abstraction: order tracking uses interface, not implementation details
        private readonly IOrderService orderService;
        private readonly ICustomerRepository customerRepository;

        // OOP - Encapsulation: currently selected order for card + tracking view
        private PharmacyOrder selectedOrder;

        public CustomerOrdersForm(string username)
        {
            InitializeComponent();
            loggedInUsername = username;

            // OOP - Polymorphism: OrderService implements IOrderService
            orderService = PharmacyDataStore.OrderService;
            customerRepository = PharmacyDataStore.CustomerRepository;
            ApplyTheme();
        }

        private void CustomerOrdersForm_Load(object sender, EventArgs e)
        {
            LoadSideLogo();
            SetupOrdersGrid();
            orderService.EnsureDemoOrder(loggedInUsername);
            BindOrders();
            htmlHeaderCustomer.Text = GetCustomerDisplayName() + " ðŸ‘¤";
            SetActiveSideNav(btnNavOrders);
        }

        private void SetupOrdersGrid()
        {
            dgvOrders.AutoGenerateColumns = false;
            dgvOrders.Columns.Clear();
            dgvOrders.Columns.Add(BuildGridColumn("ColOrderId", "Order ID", "DisplayOrderId", 90));
            dgvOrders.Columns.Add(BuildGridColumn("ColDate", "Date", "FormattedDate", 100));
            dgvOrders.Columns.Add(BuildGridColumn("ColMedicine", "Medicine", "MedicineSummary", 180));
            dgvOrders.Columns.Add(BuildGridColumn("ColTotal", "Total", "DisplayTotal", 90));
            dgvOrders.Columns.Add(BuildGridColumn("ColStatus", "Status", "StatusBadge", 140));

            DataGridViewButtonColumn actionColumn = new DataGridViewButtonColumn
            {
                Name = "ColAction",
                HeaderText = "Action",
                Text = "View",
                UseColumnTextForButtonValue = true,
                Width = 80
            };
            dgvOrders.Columns.Add(actionColumn);
            dgvOrders.Columns.Add(BuildHiddenColumn("ColRawId", "OrderId", "OrderId"));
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
            pnlSearch.FillColor = ThemeColors.White;
            pnlOrderCard.FillColor = ThemeColors.White;
            pnlStatusTracking.FillColor = ThemeColors.White;
            pnlSideDivider.FillColor = ThemeColors.LogoInner;

            htmlHeaderTitle.ForeColor = ThemeColors.White;
            htmlHeaderCustomer.ForeColor = ThemeColors.White;
            htmlSideBrand.ForeColor = ThemeColors.White;
            htmlSideSub.ForeColor = ThemeColors.InputBorder;
            htmlStatusBadge.BackColor = ThemeColors.White;
            htmlStatusBadge.ForeColor = ThemeColors.DarkGreen;

            lblFormTitle.ForeColor = ThemeColors.DarkGreen;
            lblCurrentOrders.ForeColor = ThemeColors.DarkGreen;
            lblStatusTrackingTitle.ForeColor = ThemeColors.DarkGreen;
            lblSearchOrder.ForeColor = ThemeColors.DarkGreen;
            lblOrderIdTitle.ForeColor = ThemeColors.TextDark;
            lblOrderDateTitle.ForeColor = ThemeColors.TextDark;
            lblMedicinesTitle.ForeColor = ThemeColors.TextDark;
            lblOrderTotalTitle.ForeColor = ThemeColors.DarkGreen;
            lblOrderIdValue.ForeColor = ThemeColors.TextDark;
            lblOrderDateValue.ForeColor = ThemeColors.TextDark;
            lblMedicinesList.ForeColor = ThemeColors.TextDark;
            lblOrderTotalValue.ForeColor = ThemeColors.DarkGreen;

            StyleContentLabel(lblFormTitle);
            StyleContentLabel(lblCurrentOrders);
            StyleContentLabel(lblStatusTrackingTitle);
            StyleContentLabel(lblSearchOrder);

            SmartMedFormTheme.StyleSideNavButton(btnNavDashboard);
            SmartMedFormTheme.StyleSideNavButton(btnNavMedicines);
            SmartMedFormTheme.StyleSideNavButton(btnNavCart);
            SmartMedFormTheme.StyleSideNavActiveButton(btnNavOrders);
            SmartMedFormTheme.StyleSideNavButton(btnNavPrescription);
            SmartMedFormTheme.StyleSideNavButton(btnNavProfile);
            SmartMedFormTheme.StyleSideNavButton(btnNavOffers);
            SmartMedFormTheme.StyleSideNavButton(btnNavHistory);
            SmartMedFormTheme.StyleSideLogoutButton(btnNavLogout);

            SmartMedFormTheme.StylePrimaryButton(btnSearch);
            SmartMedFormTheme.StylePrimaryButton(btnViewDetails);

            StyleTextBox(txtSearchOrder);
            StyleOrdersGrid();
            StyleTrackingLabels();
        }

        private void StyleOrdersGrid()
        {
            dgvOrders.BackgroundColor = ThemeColors.White;
            dgvOrders.BorderStyle = BorderStyle.None;
            dgvOrders.GridColor = ThemeColors.InputBorder;
            dgvOrders.ThemeStyle.HeaderStyle.BackColor = ThemeColors.DarkGreen;
            dgvOrders.ThemeStyle.HeaderStyle.ForeColor = ThemeColors.White;
            dgvOrders.ThemeStyle.RowsStyle.BackColor = ThemeColors.White;
            dgvOrders.ThemeStyle.AlternatingRowsStyle.BackColor = ThemeColors.LightGreen;
        }

        private void StyleTrackingLabels()
        {
            foreach (Control control in pnlStatusTracking.Controls)
            {
                Label label = control as Label;
                if (label != null)
                {
                    label.BackColor = ThemeColors.White;
                    label.ForeColor = ThemeColors.TextDark;
                }
            }
        }


        private void BindOrders()
        {
            List<PharmacyOrder> orders = orderService.SearchOrders(loggedInUsername, txtSearchOrder.Text);
            dgvOrders.DataSource = null;
            dgvOrders.DataSource = orders;

            if (orders.Count == 0)
            {
                selectedOrder = null;
                ClearOrderCard();
                return;
            }

            if (selectedOrder == null || orders.All(order => order.OrderId != selectedOrder.OrderId))
            {
                dgvOrders.Rows[0].Selected = true;
            }
            else
            {
                SelectOrderRow(selectedOrder.OrderId);
            }

            UpdateSelectedOrderFromGrid();
        }

        private void UpdateSelectedOrderFromGrid()
        {
            if (dgvOrders.CurrentRow == null)
            {
                selectedOrder = null;
                ClearOrderCard();
                return;
            }

            selectedOrder = dgvOrders.CurrentRow.DataBoundItem as PharmacyOrder;
            if (selectedOrder == null)
            {
                ClearOrderCard();
                return;
            }

            PopulateOrderCard(selectedOrder);
            UpdateStatusTracking(selectedOrder.Status);
        }

        private void PopulateOrderCard(PharmacyOrder order)
        {
            lblOrderIdValue.Text = "Order ID : " + order.DisplayOrderId;
            lblOrderDateValue.Text = "Date : " + order.FormattedDate;
            lblMedicinesList.Text = order.MedicineBulletList;
            lblOrderTotalValue.Text = "Total : " + order.DisplayTotal;
            htmlStatusBadge.Text = "Status: " + order.StatusBadge;
        }

        private void ClearOrderCard()
        {
            lblOrderIdValue.Text = "Order ID : -";
            lblOrderDateValue.Text = "Date : -";
            lblMedicinesList.Text = string.Empty;
            lblOrderTotalValue.Text = "Total : -";
            htmlStatusBadge.Text = "Status: -";
            UpdateStatusTracking(OrderStatus.Pending);
        }

        private void UpdateStatusTracking(OrderStatus status)
        {
            lblStepPlaced.Text = "âœ” Order Placed";
            lblStepPlaced.ForeColor = ThemeColors.PrimaryGreen;

            if (status == OrderStatus.Pending)
            {
                lblStepProcessing.Text = "âœ” Processing";
                lblStepProcessing.ForeColor = ThemeColors.PrimaryGreen;
                lblStepReady.Text = "â³ Ready for Pickup";
                lblStepReady.ForeColor = ThemeColors.DarkGreen;
                lblStepDelivered.Text = "â­• Delivered";
                lblStepDelivered.ForeColor = ThemeColors.TextMuted;
                return;
            }

            if (status == OrderStatus.Processing)
            {
                lblStepProcessing.Text = "âœ” Processing";
                lblStepProcessing.ForeColor = ThemeColors.PrimaryGreen;
                lblStepReady.Text = "â³ Ready for Pickup";
                lblStepReady.ForeColor = ThemeColors.DarkGreen;
                lblStepDelivered.Text = "â­• Delivered";
                lblStepDelivered.ForeColor = ThemeColors.TextMuted;
                return;
            }

            if (status == OrderStatus.ReadyForPickup)
            {
                lblStepProcessing.Text = "âœ” Processing";
                lblStepProcessing.ForeColor = ThemeColors.PrimaryGreen;
                lblStepReady.Text = "âœ” Ready for Pickup";
                lblStepReady.ForeColor = ThemeColors.PrimaryGreen;
                lblStepDelivered.Text = "â³ Delivered";
                lblStepDelivered.ForeColor = ThemeColors.DarkGreen;
                return;
            }

            lblStepProcessing.Text = "âœ” Processing";
            lblStepProcessing.ForeColor = ThemeColors.PrimaryGreen;
            lblStepReady.Text = "âœ” Ready for Pickup";
            lblStepReady.ForeColor = ThemeColors.PrimaryGreen;
            lblStepDelivered.Text = "âœ” Delivered";
            lblStepDelivered.ForeColor = ThemeColors.PrimaryGreen;
        }

        private void SelectOrderRow(int orderId)
        {
            foreach (DataGridViewRow row in dgvOrders.Rows)
            {
                PharmacyOrder order = row.DataBoundItem as PharmacyOrder;
                if (order != null && order.OrderId == orderId)
                {
                    row.Selected = true;
                    dgvOrders.CurrentCell = row.Cells[0];
                    break;
                }
            }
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

        private void ShowOrderDetails(PharmacyOrder order)
        {
            if (order == null)
            {
                return;
            }

            StringBuilder details = new StringBuilder();
            details.AppendLine("Order " + order.DisplayOrderId);
            details.AppendLine("Date: " + order.FormattedDate);
            details.AppendLine("Status: " + order.StatusBadge);
            details.AppendLine("Payment: " + order.PaymentMethod);
            details.AppendLine();
            details.AppendLine("Medicines:");

            foreach (OrderDetail item in order.Details)
            {
                details.AppendLine(
                    "- " + item.MedicineName + " (" + item.BuyType + ") x " + item.Quantity +
                    " = Rs." + item.LineTotal.ToString("0.##"));
            }

            details.AppendLine();
            details.AppendLine("Sub Total: Rs." + order.SubTotal.ToString("0.##"));
            details.AppendLine("Discount: Rs." + order.Discount.ToString("0.##"));
            details.AppendLine("Final Total: " + order.DisplayTotal);

            MessageBox.Show(
                details.ToString(),
                "SmartMed Pharmacy - Order Details",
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

        private void dgvOrders_SelectionChanged(object sender, EventArgs e)
        {
            UpdateSelectedOrderFromGrid();
        }

        private void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvOrders.Columns[e.ColumnIndex].Name != "ColAction")
            {
                return;
            }

            PharmacyOrder order = dgvOrders.Rows[e.RowIndex].DataBoundItem as PharmacyOrder;
            ShowOrderDetails(order);
        }

        // OOP - Abstraction: search uses IOrderService filter method
        private void btnSearch_Click(object sender, EventArgs e)
        {
            BindOrders();
        }

        // OOP - Encapsulation: shows full order details popup for selected order
        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            ShowOrderDetails(selectedOrder);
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
