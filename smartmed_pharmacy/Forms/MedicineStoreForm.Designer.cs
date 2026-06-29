namespace smartmed_pharmacy.Forms
{
    partial class MedicineStoreForm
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
            this.pnlMain = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlOffers = new Guna.UI2.WinForms.Guna2Panel();
            this.lblOffer2 = new System.Windows.Forms.Label();
            this.lblOffer1 = new System.Windows.Forms.Label();
            this.lblOffersTitle = new System.Windows.Forms.Label();
            this.flpMedicineCards = new System.Windows.Forms.FlowLayoutPanel();
            this.lblAvailableMedicines = new System.Windows.Forms.Label();
            this.pnlDivider = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlCategoryChips = new Guna.UI2.WinForms.Guna2Panel();
            this.btnCatCold = new Guna.UI2.WinForms.Guna2Button();
            this.btnCatFever = new Guna.UI2.WinForms.Guna2Button();
            this.btnCatVitamin = new Guna.UI2.WinForms.Guna2Button();
            this.btnCatPainRelief = new Guna.UI2.WinForms.Guna2Button();
            this.lblCategoriesTitle = new System.Windows.Forms.Label();
            this.pnlFilters = new Guna.UI2.WinForms.Guna2Panel();
            this.txtPriceRange = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPriceFilter = new System.Windows.Forms.Label();
            this.cmbCategory = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblCategoryFilter = new System.Windows.Forms.Label();
            this.btnSearch = new Guna.UI2.WinForms.Guna2Button();
            this.txtSearchMedicine = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblSearchMedicine = new System.Windows.Forms.Label();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.btnBackToDashboard = new Guna.UI2.WinForms.Guna2Button();
            this.pnlSideNav.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlOffers.SuspendLayout();
            this.pnlCategoryChips.SuspendLayout();
            this.pnlFilters.SuspendLayout();
            this.SuspendLayout();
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
            this.pnlSideNav.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSideNav.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.pnlSideNav.Location = new System.Drawing.Point(0, 0);
            this.pnlSideNav.Name = "pnlSideNav";
            this.pnlSideNav.Size = new System.Drawing.Size(220, 764);
            this.pnlSideNav.TabIndex = 1;
            // 
            // btnNavLogout
            // 
            this.btnNavLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnNavLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavLogout.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.btnNavLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavLogout.ForeColor = System.Drawing.Color.White;
            this.btnNavLogout.Location = new System.Drawing.Point(12, 710);
            this.btnNavLogout.Name = "btnNavLogout";
            this.btnNavLogout.Size = new System.Drawing.Size(196, 42);
            this.btnNavLogout.TabIndex = 8;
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
            this.btnNavHistory.Location = new System.Drawing.Point(12, 334);
            this.btnNavHistory.Name = "btnNavHistory";
            this.btnNavHistory.Size = new System.Drawing.Size(196, 42);
            this.btnNavHistory.TabIndex = 7;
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
            this.btnNavOffers.Location = new System.Drawing.Point(12, 286);
            this.btnNavOffers.Name = "btnNavOffers";
            this.btnNavOffers.Size = new System.Drawing.Size(196, 42);
            this.btnNavOffers.TabIndex = 6;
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
            this.btnNavProfile.Location = new System.Drawing.Point(12, 238);
            this.btnNavProfile.Name = "btnNavProfile";
            this.btnNavProfile.Size = new System.Drawing.Size(196, 42);
            this.btnNavProfile.TabIndex = 5;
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
            this.btnNavPrescription.Location = new System.Drawing.Point(12, 190);
            this.btnNavPrescription.Name = "btnNavPrescription";
            this.btnNavPrescription.Size = new System.Drawing.Size(196, 42);
            this.btnNavPrescription.TabIndex = 4;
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
            this.btnNavOrders.Location = new System.Drawing.Point(12, 142);
            this.btnNavOrders.Name = "btnNavOrders";
            this.btnNavOrders.Size = new System.Drawing.Size(196, 42);
            this.btnNavOrders.TabIndex = 3;
            this.btnNavOrders.Text = "   📦 Orders";
            this.btnNavOrders.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavOrders.Click += new System.EventHandler(this.btnNavOrders_Click);
            // 
            // btnNavCart
            // 
            this.btnNavCart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavCart.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.btnNavCart.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavCart.ForeColor = System.Drawing.Color.White;
            this.btnNavCart.Location = new System.Drawing.Point(12, 94);
            this.btnNavCart.Name = "btnNavCart";
            this.btnNavCart.Size = new System.Drawing.Size(196, 42);
            this.btnNavCart.TabIndex = 2;
            this.btnNavCart.Text = "   🛒 Cart";
            this.btnNavCart.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavCart.Click += new System.EventHandler(this.btnNavCart_Click);
            // 
            // btnNavMedicines
            // 
            this.btnNavMedicines.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNavMedicines.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnNavMedicines.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnNavMedicines.ForeColor = System.Drawing.Color.White;
            this.btnNavMedicines.Location = new System.Drawing.Point(12, 46);
            this.btnNavMedicines.Name = "btnNavMedicines";
            this.btnNavMedicines.Size = new System.Drawing.Size(196, 42);
            this.btnNavMedicines.TabIndex = 1;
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
            this.btnNavDashboard.Location = new System.Drawing.Point(12, 8);
            this.btnNavDashboard.Name = "btnNavDashboard";
            this.btnNavDashboard.Size = new System.Drawing.Size(196, 42);
            this.btnNavDashboard.TabIndex = 0;
            this.btnNavDashboard.Text = "   🏠 Dashboard";
            this.btnNavDashboard.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNavDashboard.Click += new System.EventHandler(this.btnNavDashboard_Click);
            // 
            // pnlMain
            // 
            this.pnlMain.AutoScroll = true;
            this.pnlMain.Controls.Add(this.pnlOffers);
            this.pnlMain.Controls.Add(this.flpMedicineCards);
            this.pnlMain.Controls.Add(this.lblOffersTitle);
            this.pnlMain.Controls.Add(this.lblAvailableMedicines);
            this.pnlMain.Controls.Add(this.pnlDivider);
            this.pnlMain.Controls.Add(this.pnlCategoryChips);
            this.pnlMain.Controls.Add(this.lblCategoriesTitle);
            this.pnlMain.Controls.Add(this.pnlFilters);
            this.pnlMain.Controls.Add(this.lblFormTitle);
            this.pnlMain.Controls.Add(this.btnBackToDashboard);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.pnlMain.Location = new System.Drawing.Point(220, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(880, 764);
            this.pnlMain.TabIndex = 2;
            // 
            // pnlOffers
            // 
            this.pnlOffers.Controls.Add(this.lblOffer2);
            this.pnlOffers.Controls.Add(this.lblOffer1);
            this.pnlOffers.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.pnlOffers.Location = new System.Drawing.Point(25, 613);
            this.pnlOffers.Name = "pnlOffers";
            this.pnlOffers.Size = new System.Drawing.Size(832, 100);
            this.pnlOffers.TabIndex = 8;
            // 
            // lblOffer2
            // 
            this.lblOffer2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.lblOffer2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblOffer2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblOffer2.Location = new System.Drawing.Point(0, 68);
            this.lblOffer2.Name = "lblOffer2";
            this.lblOffer2.Size = new System.Drawing.Size(832, 24);
            this.lblOffer2.TabIndex = 2;
            this.lblOffer2.Text = "💊 Vitamin C Pack - 20% Discount";
            this.lblOffer2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOffer1
            // 
            this.lblOffer1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.lblOffer1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblOffer1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblOffer1.Location = new System.Drawing.Point(0, 40);
            this.lblOffer1.Name = "lblOffer1";
            this.lblOffer1.Size = new System.Drawing.Size(832, 24);
            this.lblOffer1.TabIndex = 1;
            this.lblOffer1.Text = "💊 Panadol Strip - 10% Discount";
            this.lblOffer1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOffersTitle
            // 
            this.lblOffersTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.lblOffersTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblOffersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblOffersTitle.Location = new System.Drawing.Point(19, 582);
            this.lblOffersTitle.Name = "lblOffersTitle";
            this.lblOffersTitle.Size = new System.Drawing.Size(832, 28);
            this.lblOffersTitle.TabIndex = 0;
            this.lblOffersTitle.Text = "⭐ Special Offers";
            this.lblOffersTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flpMedicineCards
            // 
            this.flpMedicineCards.AutoScroll = true;
            this.flpMedicineCards.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.flpMedicineCards.Location = new System.Drawing.Point(25, 412);
            this.flpMedicineCards.Name = "flpMedicineCards";
            this.flpMedicineCards.Size = new System.Drawing.Size(832, 167);
            this.flpMedicineCards.TabIndex = 7;
            // 
            // lblAvailableMedicines
            // 
            this.lblAvailableMedicines.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.lblAvailableMedicines.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold);
            this.lblAvailableMedicines.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblAvailableMedicines.Location = new System.Drawing.Point(24, 381);
            this.lblAvailableMedicines.Name = "lblAvailableMedicines";
            this.lblAvailableMedicines.Size = new System.Drawing.Size(832, 28);
            this.lblAvailableMedicines.TabIndex = 6;
            this.lblAvailableMedicines.Text = "AVAILABLE MEDICINES";
            this.lblAvailableMedicines.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlDivider
            // 
            this.pnlDivider.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.pnlDivider.Location = new System.Drawing.Point(24, 376);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(832, 2);
            this.pnlDivider.TabIndex = 5;
            // 
            // pnlCategoryChips
            // 
            this.pnlCategoryChips.Controls.Add(this.btnCatCold);
            this.pnlCategoryChips.Controls.Add(this.btnCatFever);
            this.pnlCategoryChips.Controls.Add(this.btnCatVitamin);
            this.pnlCategoryChips.Controls.Add(this.btnCatPainRelief);
            this.pnlCategoryChips.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.pnlCategoryChips.Location = new System.Drawing.Point(24, 276);
            this.pnlCategoryChips.Name = "pnlCategoryChips";
            this.pnlCategoryChips.Size = new System.Drawing.Size(832, 52);
            this.pnlCategoryChips.TabIndex = 4;
            // 
            // btnCatCold
            // 
            this.btnCatCold.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCatCold.FillColor = System.Drawing.Color.White;
            this.btnCatCold.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnCatCold.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnCatCold.Location = new System.Drawing.Point(468, 8);
            this.btnCatCold.Name = "btnCatCold";
            this.btnCatCold.Size = new System.Drawing.Size(120, 36);
            this.btnCatCold.TabIndex = 3;
            this.btnCatCold.Text = "Cold";
            this.btnCatCold.Click += new System.EventHandler(this.btnCatCold_Click);
            // 
            // btnCatFever
            // 
            this.btnCatFever.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCatFever.FillColor = System.Drawing.Color.White;
            this.btnCatFever.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnCatFever.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnCatFever.Location = new System.Drawing.Point(316, 8);
            this.btnCatFever.Name = "btnCatFever";
            this.btnCatFever.Size = new System.Drawing.Size(120, 36);
            this.btnCatFever.TabIndex = 2;
            this.btnCatFever.Text = "Fever";
            this.btnCatFever.Click += new System.EventHandler(this.btnCatFever_Click);
            // 
            // btnCatVitamin
            // 
            this.btnCatVitamin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCatVitamin.FillColor = System.Drawing.Color.White;
            this.btnCatVitamin.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnCatVitamin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnCatVitamin.Location = new System.Drawing.Point(164, 8);
            this.btnCatVitamin.Name = "btnCatVitamin";
            this.btnCatVitamin.Size = new System.Drawing.Size(120, 36);
            this.btnCatVitamin.TabIndex = 1;
            this.btnCatVitamin.Text = "Vitamin";
            this.btnCatVitamin.Click += new System.EventHandler(this.btnCatVitamin_Click);
            // 
            // btnCatPainRelief
            // 
            this.btnCatPainRelief.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCatPainRelief.FillColor = System.Drawing.Color.White;
            this.btnCatPainRelief.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnCatPainRelief.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnCatPainRelief.Location = new System.Drawing.Point(12, 8);
            this.btnCatPainRelief.Name = "btnCatPainRelief";
            this.btnCatPainRelief.Size = new System.Drawing.Size(120, 36);
            this.btnCatPainRelief.TabIndex = 0;
            this.btnCatPainRelief.Text = "Pain Relief";
            this.btnCatPainRelief.Click += new System.EventHandler(this.btnCatPainRelief_Click);
            // 
            // lblCategoriesTitle
            // 
            this.lblCategoriesTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.lblCategoriesTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblCategoriesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblCategoriesTitle.Location = new System.Drawing.Point(25, 238);
            this.lblCategoriesTitle.Name = "lblCategoriesTitle";
            this.lblCategoriesTitle.Size = new System.Drawing.Size(832, 28);
            this.lblCategoriesTitle.TabIndex = 3;
            this.lblCategoriesTitle.Text = "CATEGORIES";
            this.lblCategoriesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlFilters
            // 
            this.pnlFilters.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.pnlFilters.BorderRadius = 10;
            this.pnlFilters.BorderThickness = 1;
            this.pnlFilters.Controls.Add(this.txtPriceRange);
            this.pnlFilters.Controls.Add(this.lblPriceFilter);
            this.pnlFilters.Controls.Add(this.cmbCategory);
            this.pnlFilters.Controls.Add(this.lblCategoryFilter);
            this.pnlFilters.Controls.Add(this.btnSearch);
            this.pnlFilters.Controls.Add(this.txtSearchMedicine);
            this.pnlFilters.Controls.Add(this.lblSearchMedicine);
            this.pnlFilters.FillColor = System.Drawing.Color.White;
            this.pnlFilters.Location = new System.Drawing.Point(24, 108);
            this.pnlFilters.Name = "pnlFilters";
            this.pnlFilters.Size = new System.Drawing.Size(832, 112);
            this.pnlFilters.TabIndex = 2;
            // 
            // txtPriceRange
            // 
            this.txtPriceRange.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.txtPriceRange.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPriceRange.DefaultText = "0 - 5000";
            this.txtPriceRange.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPriceRange.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.txtPriceRange.Location = new System.Drawing.Point(500, 68);
            this.txtPriceRange.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtPriceRange.Name = "txtPriceRange";
            this.txtPriceRange.PlaceholderText = "0 - 5000";
            this.txtPriceRange.SelectedText = "";
            this.txtPriceRange.Size = new System.Drawing.Size(140, 32);
            this.txtPriceRange.TabIndex = 6;
            // 
            // lblPriceFilter
            // 
            this.lblPriceFilter.AutoSize = true;
            this.lblPriceFilter.BackColor = System.Drawing.Color.White;
            this.lblPriceFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblPriceFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblPriceFilter.Location = new System.Drawing.Point(430, 72);
            this.lblPriceFilter.Name = "lblPriceFilter";
            this.lblPriceFilter.Size = new System.Drawing.Size(47, 23);
            this.lblPriceFilter.TabIndex = 5;
            this.lblPriceFilter.Text = "Price";
            // 
            // cmbCategory
            // 
            this.cmbCategory.BackColor = System.Drawing.Color.Transparent;
            this.cmbCategory.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.cmbCategory.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.cmbCategory.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.cmbCategory.ItemHeight = 30;
            this.cmbCategory.Location = new System.Drawing.Point(120, 66);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(180, 36);
            this.cmbCategory.TabIndex = 4;
            // 
            // lblCategoryFilter
            // 
            this.lblCategoryFilter.AutoSize = true;
            this.lblCategoryFilter.BackColor = System.Drawing.Color.White;
            this.lblCategoryFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblCategoryFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblCategoryFilter.Location = new System.Drawing.Point(20, 72);
            this.lblCategoryFilter.Name = "lblCategoryFilter";
            this.lblCategoryFilter.Size = new System.Drawing.Size(81, 23);
            this.lblCategoryFilter.TabIndex = 3;
            this.lblCategoryFilter.Text = "Category";
            // 
            // btnSearch
            // 
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(760, 22);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(52, 32);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "🔍";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearchMedicine
            // 
            this.txtSearchMedicine.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(215)))), ((int)(((byte)(195)))));
            this.txtSearchMedicine.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearchMedicine.DefaultText = "";
            this.txtSearchMedicine.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearchMedicine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.txtSearchMedicine.Location = new System.Drawing.Point(20, 22);
            this.txtSearchMedicine.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtSearchMedicine.Name = "txtSearchMedicine";
            this.txtSearchMedicine.PlaceholderText = "Search medicine name...";
            this.txtSearchMedicine.SelectedText = "";
            this.txtSearchMedicine.Size = new System.Drawing.Size(728, 32);
            this.txtSearchMedicine.TabIndex = 1;
            // 
            // lblSearchMedicine
            // 
            this.lblSearchMedicine.AutoSize = true;
            this.lblSearchMedicine.BackColor = System.Drawing.Color.White;
            this.lblSearchMedicine.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblSearchMedicine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblSearchMedicine.Location = new System.Drawing.Point(20, 0);
            this.lblSearchMedicine.Name = "lblSearchMedicine";
            this.lblSearchMedicine.Size = new System.Drawing.Size(136, 23);
            this.lblSearchMedicine.TabIndex = 0;
            this.lblSearchMedicine.Text = "Search Medicine";
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(61)))), ((int)(((byte)(36)))));
            this.lblFormTitle.Location = new System.Drawing.Point(24, 58);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(832, 36);
            this.lblFormTitle.TabIndex = 1;
            this.lblFormTitle.Text = "💊 Medicine Store";
            this.lblFormTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnBackToDashboard
            // 
            this.btnBackToDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBackToDashboard.FillColor = System.Drawing.Color.White;
            this.btnBackToDashboard.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnBackToDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.btnBackToDashboard.Location = new System.Drawing.Point(24, 8);
            this.btnBackToDashboard.Name = "btnBackToDashboard";
            this.btnBackToDashboard.Size = new System.Drawing.Size(180, 34);
            this.btnBackToDashboard.TabIndex = 0;
            this.btnBackToDashboard.Text = "← Back Dashboard";
            this.btnBackToDashboard.Click += new System.EventHandler(this.btnBackToDashboard_Click);
            // 
            // MedicineStoreForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 764);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSideNav);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MedicineStoreForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SmartMed Pharmacy - Medicine Store";
            this.Load += new System.EventHandler(this.MedicineStoreForm_Load);
            this.pnlSideNav.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlOffers.ResumeLayout(false);
            this.pnlCategoryChips.ResumeLayout(false);
            this.pnlFilters.ResumeLayout(false);
            this.pnlFilters.PerformLayout();
            this.ResumeLayout(false);

        }
        private Guna.UI2.WinForms.Guna2Panel pnlSideNav;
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
        private Guna.UI2.WinForms.Guna2Button btnBackToDashboard;
        private System.Windows.Forms.Label lblFormTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlFilters;
        private System.Windows.Forms.Label lblSearchMedicine;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchMedicine;
        private Guna.UI2.WinForms.Guna2Button btnSearch;
        private System.Windows.Forms.Label lblCategoryFilter;
        private Guna.UI2.WinForms.Guna2ComboBox cmbCategory;
        private System.Windows.Forms.Label lblPriceFilter;
        private Guna.UI2.WinForms.Guna2TextBox txtPriceRange;
        private System.Windows.Forms.Label lblCategoriesTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlCategoryChips;
        private Guna.UI2.WinForms.Guna2Button btnCatPainRelief;
        private Guna.UI2.WinForms.Guna2Button btnCatVitamin;
        private Guna.UI2.WinForms.Guna2Button btnCatFever;
        private Guna.UI2.WinForms.Guna2Button btnCatCold;
        private Guna.UI2.WinForms.Guna2Panel pnlDivider;
        private System.Windows.Forms.Label lblAvailableMedicines;
        private System.Windows.Forms.FlowLayoutPanel flpMedicineCards;
        private Guna.UI2.WinForms.Guna2Panel pnlOffers;
        private System.Windows.Forms.Label lblOffersTitle;
        private System.Windows.Forms.Label lblOffer1;
        private System.Windows.Forms.Label lblOffer2;
    }
}
