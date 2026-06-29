namespace smartmed_pharmacy.Forms
{
    partial class CustomerCartForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerCartForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlHeaderCustomer = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlHeaderTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pnlSideNav = new Guna.UI2.WinForms.Guna2Panel();
            this.btnNavLogout = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavHistory = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavOffers = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavProfile = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavPrescription = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavOrders = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavCart = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavMedicines = new Guna.UI2.WinForms.Guna2Button();
            this.btnNavDashboard = new Guna.UI2.WinForms.Guna2Button();
            this.pnlSideDivider = new Guna.UI2.WinForms.Guna2Panel();
            this.htmlSideSub = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.htmlSideBrand = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.picSideLogo = new System.Windows.Forms.PictureBox();
            this.pnlMain = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlPaymentPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.btnPlaceOrder = new Guna.UI2.WinForms.Guna2Button();
            this.cmbPaymentMethod = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblPaymentMethod = new System.Windows.Forms.Label();
            this.pnlCustomerPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.btnEditProfile = new Guna.UI2.WinForms.Guna2Button();
            this.lblCustomerAddressValue = new System.Windows.Forms.Label();
            this.lblCustomerAddressTitle = new System.Windows.Forms.Label();
            this.lblCustomerPhoneValue = new System.Windows.Forms.Label();
            this.lblCustomerPhoneTitle = new System.Windows.Forms.Label();
            this.lblCustomerNameValue = new System.Windows.Forms.Label();
            this.lblCustomerNameTitle = new System.Windows.Forms.Label();
            this.lblCustomerDetailsTitle = new System.Windows.Forms.Label();
            this.pnlSummaryPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.lblFinalTotalValue = new System.Windows.Forms.Label();
            this.lblFinalTotalTitle = new System.Windows.Forms.Label();
            this.lblDiscountValue = new System.Windows.Forms.Label();
            this.lblDiscountTitle = new System.Windows.Forms.Label();
            this.lblSubTotalValue = new System.Windows.Forms.Label();
            this.lblSubTotalTitle = new System.Windows.Forms.Label();
            this.lblTotalItemsValue = new System.Windows.Forms.Label();
            this.lblTotalItemsTitle = new System.Windows.Forms.Label();
            this.lblOrderSummaryTitle = new System.Windows.Forms.Label();
            this.pnlCartPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.btnRemoveItem = new Guna.UI2.WinForms.Guna2Button();
            this.numQty = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.btnPlusQty = new Guna.UI2.WinForms.Guna2Button();
            this.btnMinusQty = new Guna.UI2.WinForms.Guna2Button();
            this.lblQtyUpdate = new System.Windows.Forms.Label();
            this.dgvCart = new Guna.UI2.WinForms.Guna2DataGridView();
            this.lblCartItemsTitle = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.btnBackToMedicines = new Guna.UI2.WinForms.Guna2Button();
            this.pnlHeader.SuspendLayout();
            this.pnlSideNav.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.pnlPaymentPanel.SuspendLayout();
            this.pnlCustomerPanel.SuspendLayout();
            this.pnlSummaryPanel.SuspendLayout();
            this.pnlCartPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.htmlHeaderCustomer);
            this.pnlHeader.Controls.Add(this.htmlHeaderTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1100, 52);
            this.pnlHeader.TabIndex = 0;
            // 
            // htmlHeaderCustomer
            // 
            this.htmlHeaderCustomer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.htmlHeaderCustomer.BackColor = System.Drawing.Color.Transparent;
            this.htmlHeaderCustomer.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.htmlHeaderCustomer.ForeColor = System.Drawing.Color.White;
            this.htmlHeaderCustomer.Location = new System.Drawing.Point(900, 14);
            this.htmlHeaderCustomer.Name = "htmlHeaderCustomer";
            this.htmlHeaderCustomer.Size = new System.Drawing.Size(113, 27);
            this.htmlHeaderCustomer.TabIndex = 1;
            this.htmlHeaderCustomer.Text = "Customer 👤";
            this.htmlHeaderCustomer.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // htmlHeaderTitle
            // 
            this.htmlHeaderTitle.BackColor = System.Drawing.Color.Transparent;
            this.htmlHeaderTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13F, System.Drawing.FontStyle.Bold);
            this.htmlHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.htmlHeaderTitle.Location = new System.Drawing.Point(20, 11);
            this.htmlHeaderTitle.Name = "htmlHeaderTitle";
            this.htmlHeaderTitle.Size = new System.Drawing.Size(249, 32);
            this.htmlHeaderTitle.TabIndex = 0;
            this.htmlHeaderTitle.Text = "SMARTMED PHARMACY";
            // 
            // pnlSideNav
            // 
            this.pnlSideNav.Controls.Add(this.btnNavLogout);
            this.pnlSideNav.Controls.Add(this.btnNavHistory);
            this.pnlSideNav.Controls.Add(this.btnNavOffers);
            this.pnlSideNav.Controls.Add(this.btnNavProfile);
            this.pnlSideNav.Controls.Add(this.btnNavPrescription);
            this.pnlSideNav.Controls.Add(this.btnNavOrders);
            this.pnlSideNav.Controls.Add(this.btnNavCart);
            this.pnlSideNav.Controls.Add(this.btnNavMedicines);
            this.pnlSideNav.Controls.Add(this.btnNavDashboard);
            this.pnlSideNav.Controls.Add(this.pnlSideDivider);
            this.pnlSideNav.Controls.Add(this.htmlSideSub);
            this.pnlSideNav.Controls.Add(this.htmlSideBrand);
            this.pnlSideNav.Controls.Add(this.picSideLogo);
            this.pnlSideNav.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSideNav.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.pnlSideNav.Location = new System.Drawing.Point(0, 52);
            this.pnlSideNav.Name = "pnlSideNav";
            this.pnlSideNav.Size = new System.Drawing.Size(220, 708);
            this.pnlSideNav.TabIndex = 1;
            // 
            // btnNavLogout
            // 
            this.btnNavLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnNavLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavLogout.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.btnNavLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavLogout.ForeColor = System.Drawing.Color.White;
            this.btnNavLogout.Location = new System.Drawing.Point(12, 654);
            this.btnNavLogout.Name = "btnNavLogout";
            this.btnNavLogout.Size = new System.Drawing.Size(196, 42);
            this.btnNavLogout.TabIndex = 12;
            this.btnNavLogout.Text = "   🚪 Logout";
            this.btnNavLogout.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavLogout.Click += new System.EventHandler(this.btnNavLogout_Click);
            // 
            // btnNavHistory
            // 
            this.btnNavHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavHistory.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.btnNavHistory.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavHistory.ForeColor = System.Drawing.Color.White;
            this.btnNavHistory.Location = new System.Drawing.Point(12, 406);
            this.btnNavHistory.Name = "btnNavHistory";
            this.btnNavHistory.Size = new System.Drawing.Size(196, 42);
            this.btnNavHistory.TabIndex = 11;
            this.btnNavHistory.Text = "   📜 History";
            this.btnNavHistory.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavHistory.Click += new System.EventHandler(this.btnNavHistory_Click);
            // 
            // btnNavOffers
            // 
            this.btnNavOffers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavOffers.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.btnNavOffers.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavOffers.ForeColor = System.Drawing.Color.White;
            this.btnNavOffers.Location = new System.Drawing.Point(12, 358);
            this.btnNavOffers.Name = "btnNavOffers";
            this.btnNavOffers.Size = new System.Drawing.Size(196, 42);
            this.btnNavOffers.TabIndex = 10;
            this.btnNavOffers.Text = "   ⭐ Offers";
            this.btnNavOffers.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavOffers.Click += new System.EventHandler(this.btnNavOffers_Click);
            // 
            // btnNavProfile
            // 
            this.btnNavProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavProfile.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.btnNavProfile.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavProfile.ForeColor = System.Drawing.Color.White;
            this.btnNavProfile.Location = new System.Drawing.Point(12, 310);
            this.btnNavProfile.Name = "btnNavProfile";
            this.btnNavProfile.Size = new System.Drawing.Size(196, 42);
            this.btnNavProfile.TabIndex = 9;
            this.btnNavProfile.Text = "   👤 Profile";
            this.btnNavProfile.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavProfile.Click += new System.EventHandler(this.btnNavProfile_Click);
            // 
            // btnNavPrescription
            // 
            this.btnNavPrescription.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavPrescription.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.btnNavPrescription.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavPrescription.ForeColor = System.Drawing.Color.White;
            this.btnNavPrescription.Location = new System.Drawing.Point(12, 262);
            this.btnNavPrescription.Name = "btnNavPrescription";
            this.btnNavPrescription.Size = new System.Drawing.Size(196, 42);
            this.btnNavPrescription.TabIndex = 8;
            this.btnNavPrescription.Text = "   📄 Prescription";
            this.btnNavPrescription.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavPrescription.Click += new System.EventHandler(this.btnNavPrescription_Click);
            // 
            // btnNavOrders
            // 
            this.btnNavOrders.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavOrders.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.btnNavOrders.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavOrders.ForeColor = System.Drawing.Color.White;
            this.btnNavOrders.Location = new System.Drawing.Point(12, 214);
            this.btnNavOrders.Name = "btnNavOrders";
            this.btnNavOrders.Size = new System.Drawing.Size(196, 42);
            this.btnNavOrders.TabIndex = 7;
            this.btnNavOrders.Text = "   📦 Orders";
            this.btnNavOrders.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavOrders.Click += new System.EventHandler(this.btnNavOrders_Click);
            // 
            // btnNavCart
            // 
            this.btnNavCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavCart.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnNavCart.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavCart.ForeColor = System.Drawing.Color.White;
            this.btnNavCart.Location = new System.Drawing.Point(12, 166);
            this.btnNavCart.Name = "btnNavCart";
            this.btnNavCart.Size = new System.Drawing.Size(196, 42);
            this.btnNavCart.TabIndex = 6;
            this.btnNavCart.Text = "   🛒 Cart";
            this.btnNavCart.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavCart.Click += new System.EventHandler(this.btnNavCart_Click);
            // 
            // btnNavMedicines
            // 
            this.btnNavMedicines.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavMedicines.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.btnNavMedicines.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavMedicines.ForeColor = System.Drawing.Color.White;
            this.btnNavMedicines.Location = new System.Drawing.Point(12, 118);
            this.btnNavMedicines.Name = "btnNavMedicines";
            this.btnNavMedicines.Size = new System.Drawing.Size(196, 42);
            this.btnNavMedicines.TabIndex = 5;
            this.btnNavMedicines.Text = "   💊 Medicines";
            this.btnNavMedicines.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavMedicines.Click += new System.EventHandler(this.btnNavMedicines_Click);
            // 
            // btnNavDashboard
            // 
            this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavDashboard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavDashboard.ForeColor = System.Drawing.Color.White;
            this.btnNavDashboard.Location = new System.Drawing.Point(12, 70);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Size = new System.Drawing.Size(196, 42);
            this.btnNavDashboard.TabIndex = 4;
            this.btnNavDashboard.Text = "   🏠 Dashboard";
            this.btnNavDashboard.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            // 
            // pnlSideDivider
            // 
            this.pnlSideDivider.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(115)))), ((int)(((byte)(62)))));
            this.pnlSideDivider.Location = new System.Drawing.Point(16, 58);
            this.pnlSideDivider.Name = "pnlSideDivider";
            this.pnlSideDivider.Size = new System.Drawing.Size(188, 2);
            this.pnlSideDivider.TabIndex = 3;
            // 
            // htmlSideSub
            // 
            this.htmlSideSub.BackColor = System.Drawing.Color.Transparent;
            this.htmlSideSub.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.htmlSideSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.htmlSideSub.Location = new System.Drawing.Point(16, 36);
            this.htmlSideSub.Name = "htmlSideSub";
            this.htmlSideSub.Size = new System.Drawing.Size(84, 22);
            this.htmlSideSub.TabIndex = 2;
            this.htmlSideSub.Text = "PHARMACY";
            // 
            // htmlSideBrand
            // 
            this.htmlSideBrand.BackColor = System.Drawing.Color.Transparent;
            this.htmlSideBrand.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.htmlSideBrand.ForeColor = System.Drawing.Color.White;
            this.htmlSideBrand.Location = new System.Drawing.Point(16, 16);
            this.htmlSideBrand.Name = "htmlSideBrand";
            this.htmlSideBrand.Size = new System.Drawing.Size(96, 25);
            this.htmlSideBrand.TabIndex = 1;
            this.htmlSideBrand.Text = " SMARTMED";
            // 
            // picSideLogo
            // 
            this.picSideLogo.Location = new System.Drawing.Point(145, 10);
            this.picSideLogo.Name = "picSideLogo";
            this.picSideLogo.Size = new System.Drawing.Size(64, 48);
            this.picSideLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSideLogo.TabIndex = 0;
            this.picSideLogo.TabStop = false;
            this.picSideLogo.Visible = false;
            // 
            // pnlMain
            // 
            this.pnlMain.AutoScroll = true;
            this.pnlMain.Controls.Add(this.pnlPaymentPanel);
            this.pnlMain.Controls.Add(this.pnlCustomerPanel);
            this.pnlMain.Controls.Add(this.pnlSummaryPanel);
            this.pnlMain.Controls.Add(this.pnlCartPanel);
            this.pnlMain.Controls.Add(this.lblFormTitle);
            this.pnlMain.Controls.Add(this.btnBackToMedicines);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.pnlMain.Location = new System.Drawing.Point(220, 52);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(880, 708);
            this.pnlMain.TabIndex = 2;
            // 
            // pnlPaymentPanel
            // 
            this.pnlPaymentPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.pnlPaymentPanel.BorderRadius = 10;
            this.pnlPaymentPanel.BorderThickness = 1;
            this.pnlPaymentPanel.Controls.Add(this.btnPlaceOrder);
            this.pnlPaymentPanel.Controls.Add(this.cmbPaymentMethod);
            this.pnlPaymentPanel.Controls.Add(this.lblPaymentMethod);
            this.pnlPaymentPanel.FillColor = System.Drawing.Color.White;
            this.pnlPaymentPanel.Location = new System.Drawing.Point(24, 700);
            this.pnlPaymentPanel.Name = "pnlPaymentPanel";
            this.pnlPaymentPanel.Size = new System.Drawing.Size(832, 120);
            this.pnlPaymentPanel.TabIndex = 5;
            // 
            // btnPlaceOrder
            // 
            this.btnPlaceOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPlaceOrder.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnPlaceOrder.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnPlaceOrder.ForeColor = System.Drawing.Color.White;
            this.btnPlaceOrder.Location = new System.Drawing.Point(316, 68);
            this.btnPlaceOrder.Name = "btnPlaceOrder";
            this.btnPlaceOrder.Size = new System.Drawing.Size(200, 42);
            this.btnPlaceOrder.TabIndex = 2;
            this.btnPlaceOrder.Text = "PLACE ORDER";
            this.btnPlaceOrder.Click += new System.EventHandler(this.btnPlaceOrder_Click);
            // 
            // cmbPaymentMethod
            // 
            this.cmbPaymentMethod.BackColor = System.Drawing.Color.Transparent;
            this.cmbPaymentMethod.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.cmbPaymentMethod.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentMethod.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.cmbPaymentMethod.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.cmbPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPaymentMethod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.cmbPaymentMethod.ItemHeight = 30;
            this.cmbPaymentMethod.Location = new System.Drawing.Point(20, 36);
            this.cmbPaymentMethod.Name = "cmbPaymentMethod";
            this.cmbPaymentMethod.Size = new System.Drawing.Size(260, 36);
            this.cmbPaymentMethod.TabIndex = 1;
            // 
            // lblPaymentMethod
            // 
            this.lblPaymentMethod.AutoSize = true;
            this.lblPaymentMethod.BackColor = System.Drawing.Color.White;
            this.lblPaymentMethod.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblPaymentMethod.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblPaymentMethod.Location = new System.Drawing.Point(20, 10);
            this.lblPaymentMethod.Name = "lblPaymentMethod";
            this.lblPaymentMethod.Size = new System.Drawing.Size(144, 23);
            this.lblPaymentMethod.TabIndex = 0;
            this.lblPaymentMethod.Text = "Payment Method";
            // 
            // pnlCustomerPanel
            // 
            this.pnlCustomerPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.pnlCustomerPanel.BorderRadius = 10;
            this.pnlCustomerPanel.BorderThickness = 1;
            this.pnlCustomerPanel.Controls.Add(this.btnEditProfile);
            this.pnlCustomerPanel.Controls.Add(this.lblCustomerAddressValue);
            this.pnlCustomerPanel.Controls.Add(this.lblCustomerAddressTitle);
            this.pnlCustomerPanel.Controls.Add(this.lblCustomerPhoneValue);
            this.pnlCustomerPanel.Controls.Add(this.lblCustomerPhoneTitle);
            this.pnlCustomerPanel.Controls.Add(this.lblCustomerNameValue);
            this.pnlCustomerPanel.Controls.Add(this.lblCustomerNameTitle);
            this.pnlCustomerPanel.Controls.Add(this.lblCustomerDetailsTitle);
            this.pnlCustomerPanel.FillColor = System.Drawing.Color.White;
            this.pnlCustomerPanel.Location = new System.Drawing.Point(24, 490);
            this.pnlCustomerPanel.Name = "pnlCustomerPanel";
            this.pnlCustomerPanel.Size = new System.Drawing.Size(832, 196);
            this.pnlCustomerPanel.TabIndex = 4;
            // 
            // btnEditProfile
            // 
            this.btnEditProfile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEditProfile.FillColor = System.Drawing.Color.White;
            this.btnEditProfile.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnEditProfile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnEditProfile.Location = new System.Drawing.Point(316, 148);
            this.btnEditProfile.Name = "btnEditProfile";
            this.btnEditProfile.Size = new System.Drawing.Size(200, 36);
            this.btnEditProfile.TabIndex = 7;
            this.btnEditProfile.Text = "EDIT PROFILE";
            this.btnEditProfile.Click += new System.EventHandler(this.btnEditProfile_Click);
            // 
            // lblCustomerAddressValue
            // 
            this.lblCustomerAddressValue.AutoSize = true;
            this.lblCustomerAddressValue.BackColor = System.Drawing.Color.White;
            this.lblCustomerAddressValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCustomerAddressValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblCustomerAddressValue.Location = new System.Drawing.Point(120, 112);
            this.lblCustomerAddressValue.Name = "lblCustomerAddressValue";
            this.lblCustomerAddressValue.Size = new System.Drawing.Size(80, 23);
            this.lblCustomerAddressValue.TabIndex = 6;
            this.lblCustomerAddressValue.Text = "Colombo";
            // 
            // lblCustomerAddressTitle
            // 
            this.lblCustomerAddressTitle.AutoSize = true;
            this.lblCustomerAddressTitle.BackColor = System.Drawing.Color.White;
            this.lblCustomerAddressTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblCustomerAddressTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblCustomerAddressTitle.Location = new System.Drawing.Point(20, 112);
            this.lblCustomerAddressTitle.Name = "lblCustomerAddressTitle";
            this.lblCustomerAddressTitle.Size = new System.Drawing.Size(99, 23);
            this.lblCustomerAddressTitle.TabIndex = 5;
            this.lblCustomerAddressTitle.Text = "📍 Address";
            // 
            // lblCustomerPhoneValue
            // 
            this.lblCustomerPhoneValue.AutoSize = true;
            this.lblCustomerPhoneValue.BackColor = System.Drawing.Color.White;
            this.lblCustomerPhoneValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCustomerPhoneValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblCustomerPhoneValue.Location = new System.Drawing.Point(120, 80);
            this.lblCustomerPhoneValue.Name = "lblCustomerPhoneValue";
            this.lblCustomerPhoneValue.Size = new System.Drawing.Size(93, 23);
            this.lblCustomerPhoneValue.TabIndex = 4;
            this.lblCustomerPhoneValue.Text = "077xxxxxxx";
            // 
            // lblCustomerPhoneTitle
            // 
            this.lblCustomerPhoneTitle.AutoSize = true;
            this.lblCustomerPhoneTitle.BackColor = System.Drawing.Color.White;
            this.lblCustomerPhoneTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblCustomerPhoneTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblCustomerPhoneTitle.Location = new System.Drawing.Point(20, 80);
            this.lblCustomerPhoneTitle.Name = "lblCustomerPhoneTitle";
            this.lblCustomerPhoneTitle.Size = new System.Drawing.Size(88, 23);
            this.lblCustomerPhoneTitle.TabIndex = 3;
            this.lblCustomerPhoneTitle.Text = "📞 Phone";
            // 
            // lblCustomerNameValue
            // 
            this.lblCustomerNameValue.AutoSize = true;
            this.lblCustomerNameValue.BackColor = System.Drawing.Color.White;
            this.lblCustomerNameValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCustomerNameValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblCustomerNameValue.Location = new System.Drawing.Point(120, 48);
            this.lblCustomerNameValue.Name = "lblCustomerNameValue";
            this.lblCustomerNameValue.Size = new System.Drawing.Size(123, 23);
            this.lblCustomerNameValue.TabIndex = 2;
            this.lblCustomerNameValue.Text = "John Fernando";
            // 
            // lblCustomerNameTitle
            // 
            this.lblCustomerNameTitle.AutoSize = true;
            this.lblCustomerNameTitle.BackColor = System.Drawing.Color.White;
            this.lblCustomerNameTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblCustomerNameTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblCustomerNameTitle.Location = new System.Drawing.Point(20, 48);
            this.lblCustomerNameTitle.Name = "lblCustomerNameTitle";
            this.lblCustomerNameTitle.Size = new System.Drawing.Size(85, 23);
            this.lblCustomerNameTitle.TabIndex = 1;
            this.lblCustomerNameTitle.Text = "👤 Name";
            // 
            // lblCustomerDetailsTitle
            // 
            this.lblCustomerDetailsTitle.BackColor = System.Drawing.Color.White;
            this.lblCustomerDetailsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblCustomerDetailsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblCustomerDetailsTitle.Location = new System.Drawing.Point(0, 8);
            this.lblCustomerDetailsTitle.Name = "lblCustomerDetailsTitle";
            this.lblCustomerDetailsTitle.Size = new System.Drawing.Size(832, 28);
            this.lblCustomerDetailsTitle.TabIndex = 0;
            this.lblCustomerDetailsTitle.Text = "CUSTOMER DETAILS";
            this.lblCustomerDetailsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlSummaryPanel
            // 
            this.pnlSummaryPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.pnlSummaryPanel.BorderRadius = 10;
            this.pnlSummaryPanel.BorderThickness = 1;
            this.pnlSummaryPanel.Controls.Add(this.lblFinalTotalValue);
            this.pnlSummaryPanel.Controls.Add(this.lblFinalTotalTitle);
            this.pnlSummaryPanel.Controls.Add(this.lblDiscountValue);
            this.pnlSummaryPanel.Controls.Add(this.lblDiscountTitle);
            this.pnlSummaryPanel.Controls.Add(this.lblSubTotalValue);
            this.pnlSummaryPanel.Controls.Add(this.lblSubTotalTitle);
            this.pnlSummaryPanel.Controls.Add(this.lblTotalItemsValue);
            this.pnlSummaryPanel.Controls.Add(this.lblTotalItemsTitle);
            this.pnlSummaryPanel.Controls.Add(this.lblOrderSummaryTitle);
            this.pnlSummaryPanel.FillColor = System.Drawing.Color.White;
            this.pnlSummaryPanel.Location = new System.Drawing.Point(24, 360);
            this.pnlSummaryPanel.Name = "pnlSummaryPanel";
            this.pnlSummaryPanel.Size = new System.Drawing.Size(832, 120);
            this.pnlSummaryPanel.TabIndex = 3;
            // 
            // lblFinalTotalValue
            // 
            this.lblFinalTotalValue.AutoSize = true;
            this.lblFinalTotalValue.BackColor = System.Drawing.Color.White;
            this.lblFinalTotalValue.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblFinalTotalValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblFinalTotalValue.Location = new System.Drawing.Point(680, 84);
            this.lblFinalTotalValue.Name = "lblFinalTotalValue";
            this.lblFinalTotalValue.Size = new System.Drawing.Size(70, 25);
            this.lblFinalTotalValue.TabIndex = 8;
            this.lblFinalTotalValue.Text = "Rs.480";
            // 
            // lblFinalTotalTitle
            // 
            this.lblFinalTotalTitle.AutoSize = true;
            this.lblFinalTotalTitle.BackColor = System.Drawing.Color.White;
            this.lblFinalTotalTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblFinalTotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblFinalTotalTitle.Location = new System.Drawing.Point(520, 86);
            this.lblFinalTotalTitle.Name = "lblFinalTotalTitle";
            this.lblFinalTotalTitle.Size = new System.Drawing.Size(96, 23);
            this.lblFinalTotalTitle.TabIndex = 7;
            this.lblFinalTotalTitle.Text = "Final Total :";
            // 
            // lblDiscountValue
            // 
            this.lblDiscountValue.AutoSize = true;
            this.lblDiscountValue.BackColor = System.Drawing.Color.White;
            this.lblDiscountValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDiscountValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.lblDiscountValue.Location = new System.Drawing.Point(680, 58);
            this.lblDiscountValue.Name = "lblDiscountValue";
            this.lblDiscountValue.Size = new System.Drawing.Size(69, 23);
            this.lblDiscountValue.TabIndex = 6;
            this.lblDiscountValue.Text = "Rs.50 ⭐";
            // 
            // lblDiscountTitle
            // 
            this.lblDiscountTitle.AutoSize = true;
            this.lblDiscountTitle.BackColor = System.Drawing.Color.White;
            this.lblDiscountTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDiscountTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblDiscountTitle.Location = new System.Drawing.Point(520, 58);
            this.lblDiscountTitle.Name = "lblDiscountTitle";
            this.lblDiscountTitle.Size = new System.Drawing.Size(86, 23);
            this.lblDiscountTitle.TabIndex = 5;
            this.lblDiscountTitle.Text = "Discount :";
            // 
            // lblSubTotalValue
            // 
            this.lblSubTotalValue.AutoSize = true;
            this.lblSubTotalValue.BackColor = System.Drawing.Color.White;
            this.lblSubTotalValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubTotalValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblSubTotalValue.Location = new System.Drawing.Point(680, 32);
            this.lblSubTotalValue.Name = "lblSubTotalValue";
            this.lblSubTotalValue.Size = new System.Drawing.Size(58, 23);
            this.lblSubTotalValue.TabIndex = 4;
            this.lblSubTotalValue.Text = "Rs.530";
            // 
            // lblSubTotalTitle
            // 
            this.lblSubTotalTitle.AutoSize = true;
            this.lblSubTotalTitle.BackColor = System.Drawing.Color.White;
            this.lblSubTotalTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubTotalTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblSubTotalTitle.Location = new System.Drawing.Point(520, 32);
            this.lblSubTotalTitle.Name = "lblSubTotalTitle";
            this.lblSubTotalTitle.Size = new System.Drawing.Size(89, 23);
            this.lblSubTotalTitle.TabIndex = 3;
            this.lblSubTotalTitle.Text = "Sub Total :";
            // 
            // lblTotalItemsValue
            // 
            this.lblTotalItemsValue.AutoSize = true;
            this.lblTotalItemsValue.BackColor = System.Drawing.Color.White;
            this.lblTotalItemsValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTotalItemsValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblTotalItemsValue.Location = new System.Drawing.Point(160, 58);
            this.lblTotalItemsValue.Name = "lblTotalItemsValue";
            this.lblTotalItemsValue.Size = new System.Drawing.Size(19, 23);
            this.lblTotalItemsValue.TabIndex = 2;
            this.lblTotalItemsValue.Text = "4";
            // 
            // lblTotalItemsTitle
            // 
            this.lblTotalItemsTitle.AutoSize = true;
            this.lblTotalItemsTitle.BackColor = System.Drawing.Color.White;
            this.lblTotalItemsTitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTotalItemsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblTotalItemsTitle.Location = new System.Drawing.Point(20, 58);
            this.lblTotalItemsTitle.Name = "lblTotalItemsTitle";
            this.lblTotalItemsTitle.Size = new System.Drawing.Size(102, 23);
            this.lblTotalItemsTitle.TabIndex = 1;
            this.lblTotalItemsTitle.Text = "Total Items :";
            // 
            // lblOrderSummaryTitle
            // 
            this.lblOrderSummaryTitle.BackColor = System.Drawing.Color.White;
            this.lblOrderSummaryTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblOrderSummaryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblOrderSummaryTitle.Location = new System.Drawing.Point(0, 8);
            this.lblOrderSummaryTitle.Name = "lblOrderSummaryTitle";
            this.lblOrderSummaryTitle.Size = new System.Drawing.Size(832, 28);
            this.lblOrderSummaryTitle.TabIndex = 0;
            this.lblOrderSummaryTitle.Text = "ORDER SUMMARY";
            this.lblOrderSummaryTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlCartPanel
            // 
            this.pnlCartPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.pnlCartPanel.BorderRadius = 10;
            this.pnlCartPanel.BorderThickness = 1;
            this.pnlCartPanel.Controls.Add(this.btnRemoveItem);
            this.pnlCartPanel.Controls.Add(this.numQty);
            this.pnlCartPanel.Controls.Add(this.btnPlusQty);
            this.pnlCartPanel.Controls.Add(this.btnMinusQty);
            this.pnlCartPanel.Controls.Add(this.lblQtyUpdate);
            this.pnlCartPanel.Controls.Add(this.dgvCart);
            this.pnlCartPanel.Controls.Add(this.lblCartItemsTitle);
            this.pnlCartPanel.FillColor = System.Drawing.Color.White;
            this.pnlCartPanel.Location = new System.Drawing.Point(24, 96);
            this.pnlCartPanel.Name = "pnlCartPanel";
            this.pnlCartPanel.Size = new System.Drawing.Size(832, 276);
            this.pnlCartPanel.TabIndex = 2;
            // 
            // btnRemoveItem
            // 
            this.btnRemoveItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveItem.FillColor = System.Drawing.Color.White;
            this.btnRemoveItem.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnRemoveItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnRemoveItem.Location = new System.Drawing.Point(316, 228);
            this.btnRemoveItem.Name = "btnRemoveItem";
            this.btnRemoveItem.Size = new System.Drawing.Size(200, 36);
            this.btnRemoveItem.TabIndex = 6;
            this.btnRemoveItem.Text = "REMOVE ITEM";
            this.btnRemoveItem.Click += new System.EventHandler(this.btnRemoveItem_Click);
            // 
            // numQty
            // 
            this.numQty.BackColor = System.Drawing.Color.Transparent;
            this.numQty.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.numQty.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.numQty.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.numQty.Location = new System.Drawing.Point(188, 204);
            this.numQty.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.numQty.Maximum = new decimal(new int[] {
            99,
            0,
            0,
            0});
            this.numQty.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numQty.Name = "numQty";
            this.numQty.Size = new System.Drawing.Size(60, 36);
            this.numQty.TabIndex = 5;
            this.numQty.UpDownButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.numQty.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numQty.ValueChanged += new System.EventHandler(this.numQty_ValueChanged);
            // 
            // btnPlusQty
            // 
            this.btnPlusQty.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPlusQty.FillColor = System.Drawing.Color.White;
            this.btnPlusQty.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnPlusQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnPlusQty.Location = new System.Drawing.Point(256, 204);
            this.btnPlusQty.Name = "btnPlusQty";
            this.btnPlusQty.Size = new System.Drawing.Size(40, 36);
            this.btnPlusQty.TabIndex = 4;
            this.btnPlusQty.Text = "+";
            this.btnPlusQty.Click += new System.EventHandler(this.btnPlusQty_Click);
            // 
            // btnMinusQty
            // 
            this.btnMinusQty.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMinusQty.FillColor = System.Drawing.Color.White;
            this.btnMinusQty.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnMinusQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnMinusQty.Location = new System.Drawing.Point(140, 204);
            this.btnMinusQty.Name = "btnMinusQty";
            this.btnMinusQty.Size = new System.Drawing.Size(40, 36);
            this.btnMinusQty.TabIndex = 3;
            this.btnMinusQty.Text = "-";
            this.btnMinusQty.Click += new System.EventHandler(this.btnMinusQty_Click);
            // 
            // lblQtyUpdate
            // 
            this.lblQtyUpdate.AutoSize = true;
            this.lblQtyUpdate.BackColor = System.Drawing.Color.White;
            this.lblQtyUpdate.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblQtyUpdate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblQtyUpdate.Location = new System.Drawing.Point(20, 210);
            this.lblQtyUpdate.Name = "lblQtyUpdate";
            this.lblQtyUpdate.Size = new System.Drawing.Size(103, 23);
            this.lblQtyUpdate.TabIndex = 2;
            this.lblQtyUpdate.Text = "Qty Update:";
            // 
            // dgvCart
            // 
            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.AllowUserToDeleteRows = false;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.dgvCart.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCart.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvCart.ColumnHeadersHeight = 34;
            this.dgvCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCart.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgvCart.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.dgvCart.Location = new System.Drawing.Point(20, 44);
            this.dgvCart.MultiSelect = false;
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.ReadOnly = true;
            this.dgvCart.RowHeadersVisible = false;
            this.dgvCart.RowHeadersWidth = 51;
            this.dgvCart.RowTemplate.Height = 30;
            this.dgvCart.Size = new System.Drawing.Size(792, 148);
            this.dgvCart.TabIndex = 1;
            this.dgvCart.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.dgvCart.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.dgvCart.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.dgvCart.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.dgvCart.ThemeStyle.HeaderStyle.Height = 34;
            this.dgvCart.ThemeStyle.ReadOnly = true;
            this.dgvCart.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dgvCart.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.dgvCart.ThemeStyle.RowsStyle.Height = 30;
            this.dgvCart.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.dgvCart.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.dgvCart.SelectionChanged += new System.EventHandler(this.dgvCart_SelectionChanged);
            // 
            // lblCartItemsTitle
            // 
            this.lblCartItemsTitle.BackColor = System.Drawing.Color.White;
            this.lblCartItemsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblCartItemsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblCartItemsTitle.Location = new System.Drawing.Point(0, 8);
            this.lblCartItemsTitle.Name = "lblCartItemsTitle";
            this.lblCartItemsTitle.Size = new System.Drawing.Size(832, 28);
            this.lblCartItemsTitle.TabIndex = 0;
            this.lblCartItemsTitle.Text = "CART ITEMS";
            this.lblCartItemsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblFormTitle.Location = new System.Drawing.Point(24, 48);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(832, 36);
            this.lblFormTitle.TabIndex = 1;
            this.lblFormTitle.Text = "🛒 MY CART";
            this.lblFormTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnBackToMedicines
            // 
            this.btnBackToMedicines.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBackToMedicines.FillColor = System.Drawing.Color.White;
            this.btnBackToMedicines.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnBackToMedicines.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnBackToMedicines.Location = new System.Drawing.Point(656, 7);
            this.btnBackToMedicines.Name = "btnBackToMedicines";
            this.btnBackToMedicines.Size = new System.Drawing.Size(200, 34);
            this.btnBackToMedicines.TabIndex = 0;
            this.btnBackToMedicines.Text = "← Back to Medicines";
            this.btnBackToMedicines.Click += new System.EventHandler(this.btnBackToMedicines_Click);
            // 
            // CustomerCartForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 760);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSideNav);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "CustomerCartForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartMed Pharmacy - My Cart";
            this.Load += new System.EventHandler(this.CustomerCartForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSideNav.ResumeLayout(false);
            this.pnlSideNav.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlPaymentPanel.ResumeLayout(false);
            this.pnlPaymentPanel.PerformLayout();
            this.pnlCustomerPanel.ResumeLayout(false);
            this.pnlCustomerPanel.PerformLayout();
            this.pnlSummaryPanel.ResumeLayout(false);
            this.pnlSummaryPanel.PerformLayout();
            this.pnlCartPanel.ResumeLayout(false);
            this.pnlCartPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.ResumeLayout(false);

        }

        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlHeaderCustomer;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlHeaderTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlSideNav;
        private System.Windows.Forms.PictureBox picSideLogo;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlSideBrand;
        private Guna.UI2.WinForms.Guna2HtmlLabel htmlSideSub;
        private Guna.UI2.WinForms.Guna2Panel pnlSideDivider;
        private Guna.UI2.WinForms.Guna2Button btnNavDashboard;
        private Guna.UI2.WinForms.Guna2Button btnNavMedicines;
        private Guna.UI2.WinForms.Guna2Button btnNavCart;
        private Guna.UI2.WinForms.Guna2Button btnNavOrders;
        private Guna.UI2.WinForms.Guna2Button btnNavPrescription;
        private Guna.UI2.WinForms.Guna2Button btnNavProfile;
        private Guna.UI2.WinForms.Guna2Button btnNavOffers;
        private Guna.UI2.WinForms.Guna2Button btnNavHistory;
        private Guna.UI2.WinForms.Guna2Button btnNavLogout;
        private Guna.UI2.WinForms.Guna2Panel pnlMain;
        private Guna.UI2.WinForms.Guna2Button btnBackToMedicines;
        private System.Windows.Forms.Label lblFormTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlCartPanel;
        private System.Windows.Forms.Label lblCartItemsTitle;
        private Guna.UI2.WinForms.Guna2DataGridView dgvCart;
        private System.Windows.Forms.Label lblQtyUpdate;
        private Guna.UI2.WinForms.Guna2Button btnMinusQty;
        private Guna.UI2.WinForms.Guna2Button btnPlusQty;
        private Guna.UI2.WinForms.Guna2NumericUpDown numQty;
        private Guna.UI2.WinForms.Guna2Button btnRemoveItem;
        private Guna.UI2.WinForms.Guna2Panel pnlSummaryPanel;
        private System.Windows.Forms.Label lblOrderSummaryTitle;
        private System.Windows.Forms.Label lblTotalItemsTitle;
        private System.Windows.Forms.Label lblTotalItemsValue;
        private System.Windows.Forms.Label lblSubTotalTitle;
        private System.Windows.Forms.Label lblSubTotalValue;
        private System.Windows.Forms.Label lblDiscountTitle;
        private System.Windows.Forms.Label lblDiscountValue;
        private System.Windows.Forms.Label lblFinalTotalTitle;
        private System.Windows.Forms.Label lblFinalTotalValue;
        private Guna.UI2.WinForms.Guna2Panel pnlCustomerPanel;
        private System.Windows.Forms.Label lblCustomerDetailsTitle;
        private System.Windows.Forms.Label lblCustomerNameTitle;
        private System.Windows.Forms.Label lblCustomerNameValue;
        private System.Windows.Forms.Label lblCustomerPhoneTitle;
        private System.Windows.Forms.Label lblCustomerPhoneValue;
        private System.Windows.Forms.Label lblCustomerAddressTitle;
        private System.Windows.Forms.Label lblCustomerAddressValue;
        private Guna.UI2.WinForms.Guna2Button btnEditProfile;
        private Guna.UI2.WinForms.Guna2Panel pnlPaymentPanel;
        private System.Windows.Forms.Label lblPaymentMethod;
        private Guna.UI2.WinForms.Guna2ComboBox cmbPaymentMethod;
        private Guna.UI2.WinForms.Guna2Button btnPlaceOrder;
    }
}
