namespace smartmed_pharmacy.Forms

{

    partial class AdminMedicineStockForm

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

            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminMedicineStockForm));

            this.pnlHeader = new Guna.UI2.WinForms.Guna2Panel();

            this.htmlHeaderAdmin = new Guna.UI2.WinForms.Guna2HtmlLabel();

            this.htmlHeaderTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();

            this.pnlSideNav = new Guna.UI2.WinForms.Guna2Panel();

            this.btnNavLogout = new Guna.UI2.WinForms.Guna2Button();

            this.btnNavSettings = new Guna.UI2.WinForms.Guna2Button();

            this.btnNavReports = new Guna.UI2.WinForms.Guna2Button();

            this.btnNavOrders = new Guna.UI2.WinForms.Guna2Button();

            this.btnNavCustomers = new Guna.UI2.WinForms.Guna2Button();

            this.btnNavMedicines = new Guna.UI2.WinForms.Guna2Button();

            this.btnNavDashboard = new Guna.UI2.WinForms.Guna2Button();

            this.pnlSideDivider = new Guna.UI2.WinForms.Guna2Panel();

            this.htmlSideSub = new Guna.UI2.WinForms.Guna2HtmlLabel();

            this.htmlSideBrand = new Guna.UI2.WinForms.Guna2HtmlLabel();

            this.picSideLogo = new System.Windows.Forms.PictureBox();

            this.pnlMain = new Guna.UI2.WinForms.Guna2Panel();

            this.pnlDetailsCard = new Guna.UI2.WinForms.Guna2Panel();

            this.btnSave = new Guna.UI2.WinForms.Guna2Button();

            this.dtpExpiryDate = new Guna.UI2.WinForms.Guna2DateTimePicker();

            this.lblExpiryDate = new System.Windows.Forms.Label();

            this.txtSupplier = new Guna.UI2.WinForms.Guna2TextBox();

            this.lblSupplier = new System.Windows.Forms.Label();

            this.txtMinimumStock = new Guna.UI2.WinForms.Guna2TextBox();

            this.lblMinimumStock = new System.Windows.Forms.Label();

            this.txtCurrentStock = new Guna.UI2.WinForms.Guna2TextBox();

            this.lblCurrentStock = new System.Windows.Forms.Label();

            this.rdbBuyTypeLoose = new Guna.UI2.WinForms.Guna2RadioButton();

            this.rdbBuyTypeStrip = new Guna.UI2.WinForms.Guna2RadioButton();

            this.rdbBuyTypeBox = new Guna.UI2.WinForms.Guna2RadioButton();

            this.lblBuyType = new System.Windows.Forms.Label();

            this.txtSellingPrice = new Guna.UI2.WinForms.Guna2TextBox();

            this.lblSellingPrice = new System.Windows.Forms.Label();

            this.txtDosage = new Guna.UI2.WinForms.Guna2TextBox();

            this.lblDosage = new System.Windows.Forms.Label();

            this.cmbCategory = new Guna.UI2.WinForms.Guna2ComboBox();

            this.lblCategory = new System.Windows.Forms.Label();

            this.txtMedicineName = new Guna.UI2.WinForms.Guna2TextBox();

            this.lblMedicineName = new System.Windows.Forms.Label();

            this.htmlStockAlert = new Guna.UI2.WinForms.Guna2HtmlLabel();

            this.lblDetailsTitle = new System.Windows.Forms.Label();

            this.pnlDivider = new Guna.UI2.WinForms.Guna2Panel();

            this.pnlCrudButtons = new Guna.UI2.WinForms.Guna2Panel();

            this.btnDelete = new Guna.UI2.WinForms.Guna2Button();

            this.btnUpdate = new Guna.UI2.WinForms.Guna2Button();

            this.btnAdd = new Guna.UI2.WinForms.Guna2Button();

            this.dgvStock = new Guna.UI2.WinForms.Guna2DataGridView();

            this.lblStockInfoTitle = new System.Windows.Forms.Label();

            this.pnlSearch = new Guna.UI2.WinForms.Guna2Panel();

            this.txtSearchMedicine = new Guna.UI2.WinForms.Guna2TextBox();

            this.lblSearchTitle = new System.Windows.Forms.Label();

            this.lblFormTitle = new System.Windows.Forms.Label();

            this.pnlHeader.SuspendLayout();

            this.pnlSideNav.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).BeginInit();

            this.pnlMain.SuspendLayout();

            this.pnlDetailsCard.SuspendLayout();

            this.pnlCrudButtons.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.dgvStock)).BeginInit();

            this.pnlSearch.SuspendLayout();

            this.SuspendLayout();

            // 

            // pnlHeader

            // 

            this.pnlHeader.Controls.Add(this.htmlHeaderAdmin);

            this.pnlHeader.Controls.Add(this.htmlHeaderTitle);

            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;

            this.pnlHeader.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));

            this.pnlHeader.Location = new System.Drawing.Point(0, 0);

            this.pnlHeader.Name = "pnlHeader";

            this.pnlHeader.Size = new System.Drawing.Size(1100, 52);

            this.pnlHeader.TabIndex = 0;

            // 

            // htmlHeaderAdmin

            // 

            this.htmlHeaderAdmin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));

            this.htmlHeaderAdmin.BackColor = System.Drawing.Color.Transparent;

            this.htmlHeaderAdmin.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);

            this.htmlHeaderAdmin.ForeColor = System.Drawing.Color.White;

            this.htmlHeaderAdmin.Location = new System.Drawing.Point(900, 14);

            this.htmlHeaderAdmin.Name = "htmlHeaderAdmin";

            this.htmlHeaderAdmin.Size = new System.Drawing.Size(113, 27);

            this.htmlHeaderAdmin.TabIndex = 1;

            this.htmlHeaderAdmin.Text = "Admin 👨‍💼";

            this.htmlHeaderAdmin.TextAlignment = System.Drawing.ContentAlignment.MiddleRight;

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

            this.pnlSideNav.Controls.Add(this.btnNavSettings);

            this.pnlSideNav.Controls.Add(this.btnNavReports);

            this.pnlSideNav.Controls.Add(this.btnNavOrders);

            this.pnlSideNav.Controls.Add(this.btnNavCustomers);

            this.pnlSideNav.Controls.Add(this.btnNavMedicines);

            this.pnlSideNav.Controls.Add(this.btnNavDashboard);

            this.pnlSideNav.Controls.Add(this.pnlSideDivider);

            this.pnlSideNav.Controls.Add(this.htmlSideSub);

            this.pnlSideNav.Controls.Add(this.htmlSideBrand);

            this.pnlSideNav.Controls.Add(this.picSideLogo);

            this.pnlSideNav.Dock = System.Windows.Forms.DockStyle.Left;

            this.pnlSideNav.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));

            this.pnlSideNav.Location = new System.Drawing.Point(0, 52);

            this.pnlSideNav.Name = "pnlSideNav";

            this.pnlSideNav.Size = new System.Drawing.Size(220, 708);

            this.pnlSideNav.TabIndex = 1;

            // 

            // btnNavLogout

            // 

            this.btnNavLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));

            this.btnNavLogout.Cursor = System.Windows.Forms.Cursors.Hand;

            this.btnNavLogout.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));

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

            // btnNavSettings

            // 

            this.btnNavSettings.Cursor = System.Windows.Forms.Cursors.Hand;

            this.btnNavSettings.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));

            this.btnNavSettings.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            this.btnNavSettings.ForeColor = System.Drawing.Color.White;

            this.btnNavSettings.Location = new System.Drawing.Point(12, 358);

            this.btnNavSettings.Name = "btnNavSettings";

            this.btnNavSettings.Size = new System.Drawing.Size(196, 42);

            this.btnNavSettings.TabIndex = 11;

            this.btnNavSettings.Text = "   ⚙ Settings";

            this.btnNavSettings.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;

            this.btnNavSettings.Click += new System.EventHandler(this.btnNavSettings_Click);

            // 

            // btnNavReports

            // 

            this.btnNavReports.Cursor = System.Windows.Forms.Cursors.Hand;

            this.btnNavReports.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));

            this.btnNavReports.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            this.btnNavReports.ForeColor = System.Drawing.Color.White;

            this.btnNavReports.Location = new System.Drawing.Point(12, 310);

            this.btnNavReports.Name = "btnNavReports";

            this.btnNavReports.Size = new System.Drawing.Size(196, 42);

            this.btnNavReports.TabIndex = 10;

            this.btnNavReports.Text = "   📊 Reports";

            this.btnNavReports.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;

            this.btnNavReports.Click += new System.EventHandler(this.btnNavReports_Click);

            // 

            // btnNavOrders

            // 

            this.btnNavOrders.Cursor = System.Windows.Forms.Cursors.Hand;

            this.btnNavOrders.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));

            this.btnNavOrders.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            this.btnNavOrders.ForeColor = System.Drawing.Color.White;

            this.btnNavOrders.Location = new System.Drawing.Point(12, 262);

            this.btnNavOrders.Name = "btnNavOrders";

            this.btnNavOrders.Size = new System.Drawing.Size(196, 42);

            this.btnNavOrders.TabIndex = 9;

            this.btnNavOrders.Text = "   📦 Orders";

            this.btnNavOrders.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;

            this.btnNavOrders.Click += new System.EventHandler(this.btnNavOrders_Click);

            // 

            // btnNavCustomers

            // 

            this.btnNavCustomers.Cursor = System.Windows.Forms.Cursors.Hand;

            this.btnNavCustomers.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));

            this.btnNavCustomers.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            this.btnNavCustomers.ForeColor = System.Drawing.Color.White;

            this.btnNavCustomers.Location = new System.Drawing.Point(12, 214);

            this.btnNavCustomers.Name = "btnNavCustomers";

            this.btnNavCustomers.Size = new System.Drawing.Size(196, 42);

            this.btnNavCustomers.TabIndex = 8;

            this.btnNavCustomers.Text = "   👥 Customers";

            this.btnNavCustomers.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;

            this.btnNavCustomers.Click += new System.EventHandler(this.btnNavCustomers_Click);

            // 

            // btnNavMedicines

            // 

            this.btnNavMedicines.Cursor = System.Windows.Forms.Cursors.Hand;

            this.btnNavMedicines.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));

            this.btnNavMedicines.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            this.btnNavMedicines.ForeColor = System.Drawing.Color.White;

            this.btnNavMedicines.Location = new System.Drawing.Point(12, 166);

            this.btnNavMedicines.Name = "btnNavMedicines";

            this.btnNavMedicines.Size = new System.Drawing.Size(196, 42);

            this.btnNavMedicines.TabIndex = 7;

            this.btnNavMedicines.Text = "   💊 Medicines";

            this.btnNavMedicines.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;

            this.btnNavMedicines.Click += new System.EventHandler(this.btnNavMedicines_Click);

            // 

            // btnNavDashboard

            // 

            this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;

            this.btnNavDashboard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(8)))), ((int)(((byte)(52)))), ((int)(((byte)(62)))));

            this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            this.btnNavDashboard.ForeColor = System.Drawing.Color.White;

            this.btnNavDashboard.Location = new System.Drawing.Point(12, 118);

            this.btnNavDashboard.Name = "btnNavDashboard";

            this.btnNavDashboard.Size = new System.Drawing.Size(196, 42);

            this.btnNavDashboard.TabIndex = 6;

            this.btnNavDashboard.Text = "   🏠 Dashboard";

            this.btnNavDashboard.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;

            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);

            // 

            // pnlSideDivider

            // 

            this.pnlSideDivider.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(121)))), ((int)(((byte)(107)))));

            this.pnlSideDivider.Location = new System.Drawing.Point(16, 58);

            this.pnlSideDivider.Name = "pnlSideDivider";

            this.pnlSideDivider.Size = new System.Drawing.Size(188, 2);

            this.pnlSideDivider.TabIndex = 3;

            // 

            // htmlSideSub

            // 

            this.htmlSideSub.BackColor = System.Drawing.Color.Transparent;

            this.htmlSideSub.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);

            this.htmlSideSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));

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

            this.htmlSideBrand.Size = new System.Drawing.Size(123, 25);

            this.htmlSideBrand.TabIndex = 1;

            this.htmlSideBrand.Text = "💊 SMARTMED";

            // 

            // picSideLogo

            // 

            this.picSideLogo.Location = new System.Drawing.Point(150, 6);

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

            this.pnlMain.Controls.Add(this.pnlDetailsCard);

            this.pnlMain.Controls.Add(this.htmlStockAlert);

            this.pnlMain.Controls.Add(this.lblDetailsTitle);

            this.pnlMain.Controls.Add(this.pnlDivider);

            this.pnlMain.Controls.Add(this.pnlCrudButtons);

            this.pnlMain.Controls.Add(this.dgvStock);

            this.pnlMain.Controls.Add(this.lblStockInfoTitle);

            this.pnlMain.Controls.Add(this.pnlSearch);

            this.pnlMain.Controls.Add(this.lblFormTitle);

            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;

            this.pnlMain.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));

            this.pnlMain.Location = new System.Drawing.Point(220, 52);

            this.pnlMain.Name = "pnlMain";

            this.pnlMain.Size = new System.Drawing.Size(880, 708);

            this.pnlMain.TabIndex = 2;

            // 

            // pnlDetailsCard

            // 

            this.pnlDetailsCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));

            this.pnlDetailsCard.BorderRadius = 10;

            this.pnlDetailsCard.BorderThickness = 1;

            this.pnlDetailsCard.Controls.Add(this.btnSave);

            this.pnlDetailsCard.Controls.Add(this.dtpExpiryDate);

            this.pnlDetailsCard.Controls.Add(this.lblExpiryDate);

            this.pnlDetailsCard.Controls.Add(this.txtSupplier);

            this.pnlDetailsCard.Controls.Add(this.lblSupplier);

            this.pnlDetailsCard.Controls.Add(this.txtMinimumStock);

            this.pnlDetailsCard.Controls.Add(this.lblMinimumStock);

            this.pnlDetailsCard.Controls.Add(this.txtCurrentStock);

            this.pnlDetailsCard.Controls.Add(this.lblCurrentStock);

            this.pnlDetailsCard.Controls.Add(this.rdbBuyTypeLoose);

            this.pnlDetailsCard.Controls.Add(this.rdbBuyTypeStrip);

            this.pnlDetailsCard.Controls.Add(this.rdbBuyTypeBox);

            this.pnlDetailsCard.Controls.Add(this.lblBuyType);

            this.pnlDetailsCard.Controls.Add(this.txtSellingPrice);

            this.pnlDetailsCard.Controls.Add(this.lblSellingPrice);

            this.pnlDetailsCard.Controls.Add(this.txtDosage);

            this.pnlDetailsCard.Controls.Add(this.lblDosage);

            this.pnlDetailsCard.Controls.Add(this.cmbCategory);

            this.pnlDetailsCard.Controls.Add(this.lblCategory);

            this.pnlDetailsCard.Controls.Add(this.txtMedicineName);

            this.pnlDetailsCard.Controls.Add(this.lblMedicineName);

            this.pnlDetailsCard.FillColor = System.Drawing.Color.White;

            this.pnlDetailsCard.Location = new System.Drawing.Point(24, 468);

            this.pnlDetailsCard.Name = "pnlDetailsCard";

            this.pnlDetailsCard.Size = new System.Drawing.Size(832, 340);

            this.pnlDetailsCard.TabIndex = 8;

            // 

            // btnSave

            // 

            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;

            this.btnSave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));

            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            this.btnSave.ForeColor = System.Drawing.Color.White;

            this.btnSave.Location = new System.Drawing.Point(316, 288);

            this.btnSave.Name = "btnSave";

            this.btnSave.Size = new System.Drawing.Size(200, 42);

            this.btnSave.TabIndex = 20;

            this.btnSave.Text = "SAVE";

            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // 

            // dtpExpiryDate

            // 

            this.dtpExpiryDate.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));

            this.dtpExpiryDate.BorderRadius = 6;

            this.dtpExpiryDate.Checked = true;

            this.dtpExpiryDate.FillColor = System.Drawing.Color.White;

            this.dtpExpiryDate.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.dtpExpiryDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));

            this.dtpExpiryDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            this.dtpExpiryDate.Location = new System.Drawing.Point(432, 248);

            this.dtpExpiryDate.MaxDate = new System.DateTime(2100, 12, 31, 0, 0, 0, 0);

            this.dtpExpiryDate.MinDate = new System.DateTime(2020, 1, 1, 0, 0, 0, 0);

            this.dtpExpiryDate.Name = "dtpExpiryDate";

            this.dtpExpiryDate.Size = new System.Drawing.Size(380, 36);

            this.dtpExpiryDate.TabIndex = 19;

            this.dtpExpiryDate.Value = new System.DateTime(2027, 6, 17, 0, 0, 0, 0);

            // 

            // lblExpiryDate

            // 

            this.lblExpiryDate.AutoSize = true;

            this.lblExpiryDate.BackColor = System.Drawing.Color.White;

            this.lblExpiryDate.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            this.lblExpiryDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));

            this.lblExpiryDate.Location = new System.Drawing.Point(432, 220);

            this.lblExpiryDate.Name = "lblExpiryDate";

            this.lblExpiryDate.Size = new System.Drawing.Size(99, 23);

            this.lblExpiryDate.TabIndex = 18;

            this.lblExpiryDate.Text = "Expiry Date";

            // 

            // txtSupplier

            // 

            this.txtSupplier.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));

            this.txtSupplier.Cursor = System.Windows.Forms.Cursors.IBeam;

            this.txtSupplier.DefaultText = "";

            this.txtSupplier.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.txtSupplier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));

            this.txtSupplier.Location = new System.Drawing.Point(432, 180);

            this.txtSupplier.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);

            this.txtSupplier.Name = "txtSupplier";

            this.txtSupplier.PlaceholderText = "Enter supplier name";

            this.txtSupplier.SelectedText = "";

            this.txtSupplier.Size = new System.Drawing.Size(380, 36);

            this.txtSupplier.TabIndex = 17;

            // 

            // lblSupplier

            // 

            this.lblSupplier.AutoSize = true;

            this.lblSupplier.BackColor = System.Drawing.Color.White;

            this.lblSupplier.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            this.lblSupplier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));

            this.lblSupplier.Location = new System.Drawing.Point(432, 152);

            this.lblSupplier.Name = "lblSupplier";

            this.lblSupplier.Size = new System.Drawing.Size(75, 23);

            this.lblSupplier.TabIndex = 16;

            this.lblSupplier.Text = "Supplier";

            // 

            // txtMinimumStock

            // 

            this.txtMinimumStock.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));

            this.txtMinimumStock.Cursor = System.Windows.Forms.Cursors.IBeam;

            this.txtMinimumStock.DefaultText = "";

            this.txtMinimumStock.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.txtMinimumStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));

            this.txtMinimumStock.Location = new System.Drawing.Point(432, 112);

            this.txtMinimumStock.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);

            this.txtMinimumStock.Name = "txtMinimumStock";

            this.txtMinimumStock.PlaceholderText = "Minimum stock level";

            this.txtMinimumStock.SelectedText = "";

            this.txtMinimumStock.Size = new System.Drawing.Size(380, 36);

            this.txtMinimumStock.TabIndex = 15;

            // 

            // lblMinimumStock

            // 

            this.lblMinimumStock.AutoSize = true;

            this.lblMinimumStock.BackColor = System.Drawing.Color.White;

            this.lblMinimumStock.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            this.lblMinimumStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));

            this.lblMinimumStock.Location = new System.Drawing.Point(432, 88);

            this.lblMinimumStock.Name = "lblMinimumStock";

            this.lblMinimumStock.Size = new System.Drawing.Size(128, 23);

            this.lblMinimumStock.TabIndex = 14;

            this.lblMinimumStock.Text = "Minimum Stock";

            // 

            // txtCurrentStock

            // 

            this.txtCurrentStock.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));

            this.txtCurrentStock.Cursor = System.Windows.Forms.Cursors.IBeam;

            this.txtCurrentStock.DefaultText = "";

            this.txtCurrentStock.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.txtCurrentStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));

            this.txtCurrentStock.Location = new System.Drawing.Point(432, 44);

            this.txtCurrentStock.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);

            this.txtCurrentStock.Name = "txtCurrentStock";

            this.txtCurrentStock.PlaceholderText = "Current stock quantity";

            this.txtCurrentStock.SelectedText = "";

            this.txtCurrentStock.Size = new System.Drawing.Size(380, 36);

            this.txtCurrentStock.TabIndex = 13;

            // 

            // lblCurrentStock

            // 

            this.lblCurrentStock.AutoSize = true;

            this.lblCurrentStock.BackColor = System.Drawing.Color.White;

            this.lblCurrentStock.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            this.lblCurrentStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));

            this.lblCurrentStock.Location = new System.Drawing.Point(432, 16);

            this.lblCurrentStock.Name = "lblCurrentStock";

            this.lblCurrentStock.Size = new System.Drawing.Size(112, 23);

            this.lblCurrentStock.TabIndex = 12;

            this.lblCurrentStock.Text = "Current Stock";

            // 

            // rdbBuyTypeLoose

            // 

            this.rdbBuyTypeLoose.AutoSize = true;

            this.rdbBuyTypeLoose.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));

            this.rdbBuyTypeLoose.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));

            this.rdbBuyTypeLoose.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.rdbBuyTypeLoose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));

            this.rdbBuyTypeLoose.Location = new System.Drawing.Point(248, 320);

            this.rdbBuyTypeLoose.Name = "rdbBuyTypeLoose";

            this.rdbBuyTypeLoose.Size = new System.Drawing.Size(74, 27);

            this.rdbBuyTypeLoose.TabIndex = 11;

            this.rdbBuyTypeLoose.Text = "Loose";

            this.rdbBuyTypeLoose.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));

            // 

            // rdbBuyTypeStrip

            // 

            this.rdbBuyTypeStrip.AutoSize = true;

            this.rdbBuyTypeStrip.Checked = true;

            this.rdbBuyTypeStrip.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));

            this.rdbBuyTypeStrip.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));

            this.rdbBuyTypeStrip.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.rdbBuyTypeStrip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));

            this.rdbBuyTypeStrip.Location = new System.Drawing.Point(148, 320);

            this.rdbBuyTypeStrip.Name = "rdbBuyTypeStrip";

            this.rdbBuyTypeStrip.Size = new System.Drawing.Size(66, 27);

            this.rdbBuyTypeStrip.TabIndex = 10;

            this.rdbBuyTypeStrip.TabStop = true;

            this.rdbBuyTypeStrip.Text = "Strip";

            this.rdbBuyTypeStrip.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));

            // 

            // rdbBuyTypeBox

            // 

            this.rdbBuyTypeBox.AutoSize = true;

            this.rdbBuyTypeBox.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));

            this.rdbBuyTypeBox.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));

            this.rdbBuyTypeBox.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.rdbBuyTypeBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));

            this.rdbBuyTypeBox.Location = new System.Drawing.Point(20, 320);

            this.rdbBuyTypeBox.Name = "rdbBuyTypeBox";

            this.rdbBuyTypeBox.Size = new System.Drawing.Size(59, 27);

            this.rdbBuyTypeBox.TabIndex = 9;

            this.rdbBuyTypeBox.Text = "Box";

            this.rdbBuyTypeBox.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));

            // 

            // lblBuyType

            // 

            this.lblBuyType.AutoSize = true;

            this.lblBuyType.BackColor = System.Drawing.Color.White;

            this.lblBuyType.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            this.lblBuyType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));

            this.lblBuyType.Location = new System.Drawing.Point(20, 292);

            this.lblBuyType.Name = "lblBuyType";

            this.lblBuyType.Size = new System.Drawing.Size(78, 23);

            this.lblBuyType.TabIndex = 8;

            this.lblBuyType.Text = "Buy Type";

            // 

            // txtSellingPrice

            // 

            this.txtSellingPrice.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));

            this.txtSellingPrice.Cursor = System.Windows.Forms.Cursors.IBeam;

            this.txtSellingPrice.DefaultText = "";

            this.txtSellingPrice.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.txtSellingPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));

            this.txtSellingPrice.Location = new System.Drawing.Point(20, 248);

            this.txtSellingPrice.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);

            this.txtSellingPrice.Name = "txtSellingPrice";

            this.txtSellingPrice.PlaceholderText = "Selling price";

            this.txtSellingPrice.SelectedText = "";

            this.txtSellingPrice.Size = new System.Drawing.Size(380, 36);

            this.txtSellingPrice.TabIndex = 7;

            // 

            // lblSellingPrice

            // 

            this.lblSellingPrice.AutoSize = true;

            this.lblSellingPrice.BackColor = System.Drawing.Color.White;

            this.lblSellingPrice.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            this.lblSellingPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));

            this.lblSellingPrice.Location = new System.Drawing.Point(20, 224);

            this.lblSellingPrice.Name = "lblSellingPrice";

            this.lblSellingPrice.Size = new System.Drawing.Size(106, 23);

            this.lblSellingPrice.TabIndex = 6;

            this.lblSellingPrice.Text = "Selling Price";

            // 

            // txtDosage

            // 

            this.txtDosage.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));

            this.txtDosage.Cursor = System.Windows.Forms.Cursors.IBeam;

            this.txtDosage.DefaultText = "";

            this.txtDosage.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.txtDosage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));

            this.txtDosage.Location = new System.Drawing.Point(20, 180);

            this.txtDosage.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);

            this.txtDosage.Name = "txtDosage";

            this.txtDosage.PlaceholderText = "e.g. 500mg";

            this.txtDosage.SelectedText = "";

            this.txtDosage.Size = new System.Drawing.Size(380, 36);

            this.txtDosage.TabIndex = 5;

            // 

            // lblDosage

            // 

            this.lblDosage.AutoSize = true;

            this.lblDosage.BackColor = System.Drawing.Color.White;

            this.lblDosage.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            this.lblDosage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));

            this.lblDosage.Location = new System.Drawing.Point(20, 156);

            this.lblDosage.Name = "lblDosage";

            this.lblDosage.Size = new System.Drawing.Size(68, 23);

            this.lblDosage.TabIndex = 4;

            this.lblDosage.Text = "Dosage";

            // 

            // cmbCategory

            // 

            this.cmbCategory.BackColor = System.Drawing.Color.Transparent;

            this.cmbCategory.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));

            this.cmbCategory.BorderRadius = 6;

            this.cmbCategory.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;

            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.cmbCategory.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));

            this.cmbCategory.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));

            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.cmbCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));

            this.cmbCategory.ItemHeight = 30;

            this.cmbCategory.Location = new System.Drawing.Point(20, 112);

            this.cmbCategory.Name = "cmbCategory";

            this.cmbCategory.Size = new System.Drawing.Size(380, 36);

            this.cmbCategory.TabIndex = 3;

            // 

            // lblCategory

            // 

            this.lblCategory.AutoSize = true;

            this.lblCategory.BackColor = System.Drawing.Color.White;

            this.lblCategory.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));

            this.lblCategory.Location = new System.Drawing.Point(20, 88);

            this.lblCategory.Name = "lblCategory";

            this.lblCategory.Size = new System.Drawing.Size(81, 23);

            this.lblCategory.TabIndex = 2;

            this.lblCategory.Text = "Category";

            // 

            // txtMedicineName

            // 

            this.txtMedicineName.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));

            this.txtMedicineName.Cursor = System.Windows.Forms.Cursors.IBeam;

            this.txtMedicineName.DefaultText = "";

            this.txtMedicineName.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.txtMedicineName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));

            this.txtMedicineName.Location = new System.Drawing.Point(20, 44);

            this.txtMedicineName.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);

            this.txtMedicineName.Name = "txtMedicineName";

            this.txtMedicineName.PlaceholderText = "Enter medicine name";

            this.txtMedicineName.SelectedText = "";

            this.txtMedicineName.Size = new System.Drawing.Size(380, 36);

            this.txtMedicineName.TabIndex = 1;

            // 

            // lblMedicineName

            // 

            this.lblMedicineName.AutoSize = true;

            this.lblMedicineName.BackColor = System.Drawing.Color.White;

            this.lblMedicineName.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            this.lblMedicineName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));

            this.lblMedicineName.Location = new System.Drawing.Point(20, 16);

            this.lblMedicineName.Name = "lblMedicineName";

            this.lblMedicineName.Size = new System.Drawing.Size(133, 23);

            this.lblMedicineName.TabIndex = 0;

            this.lblMedicineName.Text = "Medicine Name";

            // 

            // htmlStockAlert

            // 

            this.htmlStockAlert.BackColor = System.Drawing.Color.Transparent;

            this.htmlStockAlert.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            this.htmlStockAlert.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));

            this.htmlStockAlert.Location = new System.Drawing.Point(24, 436);

            this.htmlStockAlert.Name = "htmlStockAlert";

            this.htmlStockAlert.Size = new System.Drawing.Size(832, 24);

            this.htmlStockAlert.TabIndex = 7;

            this.htmlStockAlert.Text = "";

            this.htmlStockAlert.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;

            // 

            // lblDetailsTitle

            // 

            this.lblDetailsTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));

            this.lblDetailsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);

            this.lblDetailsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));

            this.lblDetailsTitle.Location = new System.Drawing.Point(24, 404);

            this.lblDetailsTitle.Name = "lblDetailsTitle";

            this.lblDetailsTitle.Size = new System.Drawing.Size(832, 28);

            this.lblDetailsTitle.TabIndex = 6;

            this.lblDetailsTitle.Text = "MEDICINE DETAILS";

            this.lblDetailsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 

            // pnlDivider

            // 

            this.pnlDivider.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(203)))), ((int)(((byte)(196)))));

            this.pnlDivider.Location = new System.Drawing.Point(24, 392);

            this.pnlDivider.Name = "pnlDivider";

            this.pnlDivider.Size = new System.Drawing.Size(832, 2);

            this.pnlDivider.TabIndex = 5;

            // 

            // pnlCrudButtons

            // 

            this.pnlCrudButtons.Controls.Add(this.btnDelete);

            this.pnlCrudButtons.Controls.Add(this.btnUpdate);

            this.pnlCrudButtons.Controls.Add(this.btnAdd);

            this.pnlCrudButtons.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));

            this.pnlCrudButtons.Location = new System.Drawing.Point(24, 340);

            this.pnlCrudButtons.Name = "pnlCrudButtons";

            this.pnlCrudButtons.Size = new System.Drawing.Size(832, 44);

            this.pnlCrudButtons.TabIndex = 4;

            // 

            // btnDelete

            // 

            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;

            this.btnDelete.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));

            this.btnDelete.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            this.btnDelete.ForeColor = System.Drawing.Color.White;

            this.btnDelete.Location = new System.Drawing.Point(552, 2);

            this.btnDelete.Name = "btnDelete";

            this.btnDelete.Size = new System.Drawing.Size(180, 40);

            this.btnDelete.TabIndex = 2;

            this.btnDelete.Text = "DELETE";

            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // 

            // btnUpdate

            // 

            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;

            this.btnUpdate.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));

            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            this.btnUpdate.ForeColor = System.Drawing.Color.White;

            this.btnUpdate.Location = new System.Drawing.Point(326, 2);

            this.btnUpdate.Name = "btnUpdate";

            this.btnUpdate.Size = new System.Drawing.Size(180, 40);

            this.btnUpdate.TabIndex = 1;

            this.btnUpdate.Text = "UPDATE";

            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

            // 

            // btnAdd

            // 

            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;

            this.btnAdd.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));

            this.btnAdd.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            this.btnAdd.ForeColor = System.Drawing.Color.White;

            this.btnAdd.Location = new System.Drawing.Point(100, 2);

            this.btnAdd.Name = "btnAdd";

            this.btnAdd.Size = new System.Drawing.Size(180, 40);

            this.btnAdd.TabIndex = 0;

            this.btnAdd.Text = "ADD";

            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // 

            // dgvStock

            // 

            this.dgvStock.AllowUserToAddRows = false;

            this.dgvStock.AllowUserToDeleteRows = false;

            this.dgvStock.AllowUserToResizeRows = false;

            this.dgvStock.BackgroundColor = System.Drawing.Color.White;

            this.dgvStock.ColumnHeadersHeight = 34;

            this.dgvStock.Location = new System.Drawing.Point(24, 188);

            this.dgvStock.Name = "dgvStock";

            this.dgvStock.ReadOnly = true;

            this.dgvStock.RowHeadersVisible = false;

            this.dgvStock.RowHeadersWidth = 51;

            this.dgvStock.RowTemplate.Height = 30;

            this.dgvStock.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.dgvStock.Size = new System.Drawing.Size(832, 140);

            this.dgvStock.TabIndex = 3;

            this.dgvStock.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));

            this.dgvStock.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;

            this.dgvStock.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;

            this.dgvStock.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;

            this.dgvStock.ThemeStyle.BackColor = System.Drawing.Color.White;

            this.dgvStock.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));

            this.dgvStock.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));

            this.dgvStock.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;

            this.dgvStock.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            this.dgvStock.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;

            this.dgvStock.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            this.dgvStock.ThemeStyle.HeaderStyle.Height = 34;

            this.dgvStock.ThemeStyle.ReadOnly = true;

            this.dgvStock.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;

            this.dgvStock.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;

            this.dgvStock.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.dgvStock.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));

            this.dgvStock.ThemeStyle.RowsStyle.Height = 30;

            this.dgvStock.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));

            this.dgvStock.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));

            this.dgvStock.SelectionChanged += new System.EventHandler(this.dgvStock_SelectionChanged);

            // 

            // lblStockInfoTitle

            // 

            this.lblStockInfoTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));

            this.lblStockInfoTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);

            this.lblStockInfoTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));

            this.lblStockInfoTitle.Location = new System.Drawing.Point(24, 156);

            this.lblStockInfoTitle.Name = "lblStockInfoTitle";

            this.lblStockInfoTitle.Size = new System.Drawing.Size(832, 28);

            this.lblStockInfoTitle.TabIndex = 2;

            this.lblStockInfoTitle.Text = "STOCK INFORMATION";

            this.lblStockInfoTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 

            // pnlSearch

            // 

            this.pnlSearch.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));

            this.pnlSearch.BorderRadius = 10;

            this.pnlSearch.BorderThickness = 1;

            this.pnlSearch.Controls.Add(this.txtSearchMedicine);

            this.pnlSearch.Controls.Add(this.lblSearchTitle);

            this.pnlSearch.FillColor = System.Drawing.Color.White;

            this.pnlSearch.Location = new System.Drawing.Point(24, 72);

            this.pnlSearch.Name = "pnlSearch";

            this.pnlSearch.Size = new System.Drawing.Size(832, 76);

            this.pnlSearch.TabIndex = 1;

            // 

            // txtSearchMedicine

            // 

            this.txtSearchMedicine.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(223)))), ((int)(((byte)(219)))));

            this.txtSearchMedicine.Cursor = System.Windows.Forms.Cursors.IBeam;

            this.txtSearchMedicine.DefaultText = "";

            this.txtSearchMedicine.Font = new System.Drawing.Font("Segoe UI", 10F);

            this.txtSearchMedicine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(55)))), ((int)(((byte)(58)))));

            this.txtSearchMedicine.Location = new System.Drawing.Point(16, 36);

            this.txtSearchMedicine.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);

            this.txtSearchMedicine.Name = "txtSearchMedicine";

            this.txtSearchMedicine.PlaceholderText = "Search by medicine name...";

            this.txtSearchMedicine.SelectedText = "";

            this.txtSearchMedicine.Size = new System.Drawing.Size(800, 32);

            this.txtSearchMedicine.TabIndex = 1;

            this.txtSearchMedicine.TextChanged += new System.EventHandler(this.txtSearchMedicine_TextChanged);

            // 

            // lblSearchTitle

            // 

            this.lblSearchTitle.AutoSize = true;

            this.lblSearchTitle.BackColor = System.Drawing.Color.White;

            this.lblSearchTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);

            this.lblSearchTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));

            this.lblSearchTitle.Location = new System.Drawing.Point(16, 12);

            this.lblSearchTitle.Name = "lblSearchTitle";

            this.lblSearchTitle.Size = new System.Drawing.Size(175, 23);

            this.lblSearchTitle.TabIndex = 0;

            this.lblSearchTitle.Text = "🔍 Search Medicine";

            // 

            // lblFormTitle

            // 

            this.lblFormTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));

            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);

            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(96)))), ((int)(((byte)(100)))));

            this.lblFormTitle.Location = new System.Drawing.Point(24, 24);

            this.lblFormTitle.Name = "lblFormTitle";

            this.lblFormTitle.Size = new System.Drawing.Size(832, 36);

            this.lblFormTitle.TabIndex = 0;

            this.lblFormTitle.Text = "💊 MEDICINE STOCK MANAGEMENT";

            this.lblFormTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 

            // AdminMedicineStockForm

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

            this.Name = "AdminMedicineStockForm";

            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Text = "SmartMed Pharmacy - Medicine Stock Management";

            this.Load += new System.EventHandler(this.AdminMedicineStockForm_Load);

            this.pnlHeader.ResumeLayout(false);

            this.pnlHeader.PerformLayout();

            this.pnlSideNav.ResumeLayout(false);

            this.pnlSideNav.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)(this.picSideLogo)).EndInit();

            this.pnlMain.ResumeLayout(false);

            this.pnlDetailsCard.ResumeLayout(false);

            this.pnlDetailsCard.PerformLayout();

            this.pnlCrudButtons.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)(this.dgvStock)).EndInit();

            this.pnlSearch.ResumeLayout(false);

            this.pnlSearch.PerformLayout();

            this.ResumeLayout(false);



        }



        private Guna.UI2.WinForms.Guna2Panel pnlHeader;

        private Guna.UI2.WinForms.Guna2HtmlLabel htmlHeaderAdmin;

        private Guna.UI2.WinForms.Guna2HtmlLabel htmlHeaderTitle;

        private Guna.UI2.WinForms.Guna2Panel pnlSideNav;

        private System.Windows.Forms.PictureBox picSideLogo;

        private Guna.UI2.WinForms.Guna2HtmlLabel htmlSideBrand;

        private Guna.UI2.WinForms.Guna2HtmlLabel htmlSideSub;

        private Guna.UI2.WinForms.Guna2Panel pnlSideDivider;

        private Guna.UI2.WinForms.Guna2Button btnNavDashboard;

        private Guna.UI2.WinForms.Guna2Button btnNavMedicines;

        private Guna.UI2.WinForms.Guna2Button btnNavCustomers;

        private Guna.UI2.WinForms.Guna2Button btnNavOrders;

        private Guna.UI2.WinForms.Guna2Button btnNavReports;

        private Guna.UI2.WinForms.Guna2Button btnNavSettings;

        private Guna.UI2.WinForms.Guna2Button btnNavLogout;

        private Guna.UI2.WinForms.Guna2Panel pnlMain;

        private System.Windows.Forms.Label lblFormTitle;

        private Guna.UI2.WinForms.Guna2Panel pnlSearch;

        private System.Windows.Forms.Label lblSearchTitle;

        private Guna.UI2.WinForms.Guna2TextBox txtSearchMedicine;

        private System.Windows.Forms.Label lblStockInfoTitle;

        private Guna.UI2.WinForms.Guna2DataGridView dgvStock;

        private Guna.UI2.WinForms.Guna2Panel pnlCrudButtons;

        private Guna.UI2.WinForms.Guna2Button btnAdd;

        private Guna.UI2.WinForms.Guna2Button btnUpdate;

        private Guna.UI2.WinForms.Guna2Button btnDelete;

        private Guna.UI2.WinForms.Guna2Panel pnlDivider;

        private System.Windows.Forms.Label lblDetailsTitle;

        private Guna.UI2.WinForms.Guna2HtmlLabel htmlStockAlert;

        private Guna.UI2.WinForms.Guna2Panel pnlDetailsCard;

        private System.Windows.Forms.Label lblMedicineName;

        private Guna.UI2.WinForms.Guna2TextBox txtMedicineName;

        private System.Windows.Forms.Label lblCategory;

        private Guna.UI2.WinForms.Guna2ComboBox cmbCategory;

        private System.Windows.Forms.Label lblDosage;

        private Guna.UI2.WinForms.Guna2TextBox txtDosage;

        private System.Windows.Forms.Label lblSellingPrice;

        private Guna.UI2.WinForms.Guna2TextBox txtSellingPrice;

        private System.Windows.Forms.Label lblBuyType;

        private Guna.UI2.WinForms.Guna2RadioButton rdbBuyTypeBox;

        private Guna.UI2.WinForms.Guna2RadioButton rdbBuyTypeStrip;

        private Guna.UI2.WinForms.Guna2RadioButton rdbBuyTypeLoose;

        private System.Windows.Forms.Label lblCurrentStock;

        private Guna.UI2.WinForms.Guna2TextBox txtCurrentStock;

        private System.Windows.Forms.Label lblMinimumStock;

        private Guna.UI2.WinForms.Guna2TextBox txtMinimumStock;

        private System.Windows.Forms.Label lblSupplier;

        private Guna.UI2.WinForms.Guna2TextBox txtSupplier;

        private System.Windows.Forms.Label lblExpiryDate;

        private Guna.UI2.WinForms.Guna2DateTimePicker dtpExpiryDate;

        private Guna.UI2.WinForms.Guna2Button btnSave;

    }

}


