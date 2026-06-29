using System;
using smartmed_pharmacy.Repositories;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Singleton pattern: one shared data store for login, cart, and orders.
    /// Both AuthenticationService and CustomerService use the same customer list.
    /// </summary>
    public static class PharmacyDataStore
    {
        public static readonly CustomerRepository CustomerRepository = new CustomerRepository();
        public static readonly AdminRepository AdminRepository = new AdminRepository();
        public static readonly MedicineRepository MedicineRepository = new MedicineRepository();
        public static readonly OrderRepository OrderRepository = new OrderRepository();
        public static readonly CartRepository CartRepository = new CartRepository();
        public static readonly PrescriptionRepository PrescriptionRepository = new PrescriptionRepository();
        public static readonly SettingsRepository SettingsRepository = new SettingsRepository();
        public static readonly CartService CartService = new CartService(CartRepository);
        public static readonly MedicineStoreService MedicineStoreService = new MedicineStoreService(MedicineRepository);
        public static readonly OrderService OrderService;
        public static readonly PrescriptionService PrescriptionService;
        public static readonly CustomerProfileService CustomerProfileService;
        public static readonly PromotionService PromotionService;
        public static readonly OrderHistoryService OrderHistoryService;
        public static readonly AdminDashboardService AdminDashboardService;
        public static readonly AdminMedicineStockService AdminMedicineStockService;
        public static readonly AdminCustomerService AdminCustomerService;
        public static readonly AdminOrderService AdminOrderService;
        public static readonly AdminReportService AdminReportService;
        public static readonly AdminSettingsService AdminSettingsService;
        public static readonly SuperAdminDashboardService SuperAdminDashboardService;
        public static readonly SuperAdminAdminService SuperAdminAdminService;
        public static readonly SuperAdminReportService SuperAdminReportService;
        public static readonly SuperAdminSettingsService SuperAdminSettingsService;

        static PharmacyDataStore()
        {
            OrderService = new OrderService(CartService, MedicineStoreService, CustomerRepository, OrderRepository);
            PrescriptionService = new PrescriptionService(CustomerRepository, PrescriptionRepository);
            CustomerProfileService = new CustomerProfileService(CustomerRepository);
            PromotionService = new PromotionService(MedicineStoreService);
            OrderHistoryService = new OrderHistoryService(
                OrderService,
                CustomerRepository,
                new OrderHistoryPdfExporter());
            AdminDashboardService = new AdminDashboardService(
                OrderService,
                MedicineStoreService,
                CustomerRepository);
            AdminMedicineStockService = new AdminMedicineStockService(MedicineRepository);
            AdminCustomerService = new AdminCustomerService(CustomerRepository, OrderHistoryService);
            AdminOrderService = new AdminOrderService(OrderService, CustomerRepository);
            AdminReportService = new AdminReportService(
                OrderService,
                AdminMedicineStockService,
                CustomerRepository,
                new AdminReportPdfExporter());
            AdminSettingsService = new AdminSettingsService(AdminRepository, SettingsRepository);
            SuperAdminDashboardService = new SuperAdminDashboardService(
                AdminRepository,
                CustomerRepository,
                OrderService,
                AdminMedicineStockService);
            SuperAdminAdminService = new SuperAdminAdminService(AdminRepository);
            SuperAdminReportService = new SuperAdminReportService(
                AdminRepository,
                CustomerRepository,
                OrderService,
                new SuperAdminReportPdfExporter());
            SuperAdminSettingsService = new SuperAdminSettingsService(
                AdminRepository,
                CustomerRepository);
        }
    }
}
