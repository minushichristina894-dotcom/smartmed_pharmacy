using System;
using System.Collections.Generic;
using System.Linq;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Repositories;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Polymorphism: concrete admin report service for sales, stock, and customer history.
    /// </summary>
    public class AdminReportService : IAdminReportService
    {
        public const string SalesReportType = "Sales Report";
        public const string StockReportType = "Stock Report";
        public const string CustomerOrderHistoryType = "Customer Order History";

        private readonly IOrderService _orderService;
        private readonly IAdminMedicineStockService _stockService;
        private readonly ICustomerRepository _customerRepository;
        private readonly IAdminReportExporter _reportExporter;
        private int _nextReportId = 1;

        public AdminReportService(
            IOrderService orderService,
            IAdminMedicineStockService stockService,
            ICustomerRepository customerRepository,
            IAdminReportExporter reportExporter)
        {
            _orderService = orderService;
            _stockService = stockService;
            _customerRepository = customerRepository;
            _reportExporter = reportExporter;
        }

        public List<string> GetReportTypes()
        {
            return new List<string>
            {
                SalesReportType,
                StockReportType,
                CustomerOrderHistoryType
            };
        }

        public AdminReportResult GenerateReport(string reportType, DateTime fromDate, DateTime toDate)
        {
            if (toDate < fromDate)
            {
                throw new ArgumentException("To date cannot be earlier than From date.");
            }

            _orderService.EnsureDemoOrder("customer");
            _orderService.EnsureDemoAdminOrders();

            DateTime rangeStart = fromDate.Date;
            DateTime rangeEnd = toDate.Date.AddDays(1).AddTicks(-1);

            // OOP - Polymorphism: each report type uses the same interface but different logic
            if (string.Equals(reportType, SalesReportType, StringComparison.OrdinalIgnoreCase))
            {
                return BuildSalesReport(rangeStart, rangeEnd);
            }

            if (string.Equals(reportType, StockReportType, StringComparison.OrdinalIgnoreCase))
            {
                return BuildStockReport();
            }

            if (string.Equals(reportType, CustomerOrderHistoryType, StringComparison.OrdinalIgnoreCase))
            {
                return BuildCustomerOrderHistoryReport(rangeStart, rangeEnd);
            }

            throw new ArgumentException("Please select a valid report type.");
        }

        public void ExportReportPdf(string filePath, AdminReportResult report)
        {
            _reportExporter.Export(filePath, report);
        }

        private AdminReportResult BuildSalesReport(DateTime fromDate, DateTime toDate)
        {
            List<PharmacyOrder> orders = FilterOrdersByDate(fromDate, toDate);
            List<SalesReportRow> rows = new List<SalesReportRow>();

            foreach (PharmacyOrder order in orders)
            {
                foreach (OrderDetail detail in order.Details)
                {
                    rows.Add(new SalesReportRow
                    {
                        ReportID = _nextReportId++,
                        ReportType = SalesReportType,
                        Date = order.OrderDate,
                        Medicine = detail.MedicineName,
                        Quantity = detail.Quantity,
                        TotalAmount = detail.LineTotal
                    });
                }
            }

            decimal totalSales = orders.Sum(order => order.FinalTotal);
            int medicinesSold = rows.Sum(row => row.Quantity);
            int customerCount = orders.Select(order => order.Username).Distinct(StringComparer.OrdinalIgnoreCase).Count();
            string bestSeller = rows
                .GroupBy(row => row.Medicine)
                .OrderByDescending(group => group.Sum(item => item.Quantity))
                .Select(group => group.Key)
                .FirstOrDefault() ?? "N/A";

            List<AdminReportChartPoint> chartPoints = orders
                .GroupBy(order => order.OrderDate.Date)
                .OrderBy(group => group.Key)
                .Select(group => new AdminReportChartPoint
                {
                    Label = group.Key.ToString("dd/MM"),
                    Value = group.Sum(order => order.FinalTotal)
                })
                .ToList();

            return new AdminReportResult
            {
                Header = new Report
                {
                    ReportID = _nextReportId++,
                    ReportType = SalesReportType,
                    Date = DateTime.Now,
                    TotalAmount = totalSales
                },
                Summary = new AdminReportSummary
                {
                    Card1Title = "Total Sales",
                    Card1Value = "Rs." + totalSales.ToString("N0"),
                    Card2Title = "Orders",
                    Card2Value = orders.Count.ToString("N0"),
                    Card3Title = "Medicines Sold",
                    Card3Value = medicinesSold.ToString("N0"),
                    Card4Title = "Customers",
                    Card4Value = customerCount.ToString("N0"),
                    ExtraInfo = "Best Selling Medicine: " + bestSeller
                },
                ChartPoints = chartPoints,
                SalesRows = rows.OrderBy(row => row.Date).ToList(),
                ChartTitle = "DAILY SALES CHART",
                TableTitle = "Sales Report Table"
            };
        }

        private AdminReportResult BuildStockReport()
        {
            List<MedicineStockRow> stockRows = _stockService.SearchStock(string.Empty);
            List<StockReportRow> rows = new List<StockReportRow>();
            DateTime today = DateTime.Today;

            foreach (MedicineStockRow stockRow in stockRows)
            {
                MedicineStockDetail detail = _stockService.GetStockDetail(stockRow.Id);
                bool isExpired = detail != null && detail.ExpiryDate.Date < today;
                bool isLowStock = stockRow.Stock < stockRow.Min;

                string status = isExpired
                    ? "EXPIRED"
                    : StockStatusHelper.GetStockStatus(stockRow.Stock, stockRow.Min);

                rows.Add(new StockReportRow
                {
                    MedicineName = stockRow.Name,
                    CurrentStock = stockRow.Stock,
                    StockStatus = status,
                    ExpiryDate = detail != null ? detail.ExpiryDate.ToString("dd/MM/yyyy") : "-",
                    IsExpired = isExpired,
                    IsLowStock = isLowStock
                });
            }

            int lowStockCount = rows.Count(row => row.IsLowStock && !row.IsExpired);
            int expiredCount = rows.Count(row => row.IsExpired);
            int totalUnits = rows.Sum(row => row.CurrentStock);

            List<AdminReportChartPoint> chartPoints = rows
                .OrderByDescending(row => row.CurrentStock)
                .Take(6)
                .Select(row => new AdminReportChartPoint
                {
                    Label = row.MedicineName,
                    Value = row.CurrentStock
                })
                .ToList();

            return new AdminReportResult
            {
                Header = new Report
                {
                    ReportID = _nextReportId++,
                    ReportType = StockReportType,
                    Date = DateTime.Now,
                    TotalAmount = totalUnits
                },
                Summary = new AdminReportSummary
                {
                    Card1Title = "Medicines",
                    Card1Value = rows.Count.ToString("N0"),
                    Card2Title = "Total Stock",
                    Card2Value = totalUnits.ToString("N0"),
                    Card3Title = "Low Stock Items",
                    Card3Value = lowStockCount.ToString("N0"),
                    Card4Title = "Expired",
                    Card4Value = expiredCount.ToString("N0"),
                    ExtraInfo = "Stock report shows current inventory levels."
                },
                ChartPoints = chartPoints,
                StockRows = rows,
                ChartTitle = "STOCK LEVEL CHART",
                TableTitle = "Stock Report Table"
            };
        }

        private AdminReportResult BuildCustomerOrderHistoryReport(DateTime fromDate, DateTime toDate)
        {
            List<PharmacyOrder> orders = FilterOrdersByDate(fromDate, toDate);
            List<CustomerOrderReportRow> rows = orders
                .Select(order => new CustomerOrderReportRow
                {
                    ReportID = order.OrderId,
                    ReportType = CustomerOrderHistoryType,
                    Date = order.OrderDate,
                    CustomerName = ResolveCustomerName(order.Username),
                    Medicines = order.MedicineSummary,
                    TotalAmount = order.FinalTotal,
                    OrderStatus = OrderStatusHelper.GetHistoryStatusBadge(order.Status)
                })
                .ToList();

            decimal totalSales = orders.Sum(order => order.FinalTotal);
            int customerCount = orders.Select(order => order.Username).Distinct(StringComparer.OrdinalIgnoreCase).Count();
            int deliveredCount = orders.Count(order => order.Status == OrderStatus.Delivered);

            List<AdminReportChartPoint> chartPoints = orders
                .GroupBy(order => order.OrderDate.Date)
                .OrderBy(group => group.Key)
                .Select(group => new AdminReportChartPoint
                {
                    Label = group.Key.ToString("dd/MM"),
                    Value = group.Count()
                })
                .ToList();

            return new AdminReportResult
            {
                Header = new Report
                {
                    ReportID = _nextReportId++,
                    ReportType = CustomerOrderHistoryType,
                    Date = DateTime.Now,
                    TotalAmount = totalSales
                },
                Summary = new AdminReportSummary
                {
                    Card1Title = "Total Sales",
                    Card1Value = "Rs." + totalSales.ToString("N0"),
                    Card2Title = "Orders",
                    Card2Value = orders.Count.ToString("N0"),
                    Card3Title = "Customers",
                    Card3Value = customerCount.ToString("N0"),
                    Card4Title = "Delivered",
                    Card4Value = deliveredCount.ToString("N0")
                },
                ChartPoints = chartPoints,
                CustomerOrderRows = rows,
                ChartTitle = "DAILY ORDERS CHART",
                TableTitle = "Customer Order History Table"
            };
        }

        private List<PharmacyOrder> FilterOrdersByDate(DateTime fromDate, DateTime toDate)
        {
            return _orderService.GetAllOrders()
                .Where(order => order.OrderDate >= fromDate && order.OrderDate <= toDate)
                .OrderByDescending(order => order.OrderDate)
                .ToList();
        }

        private string ResolveCustomerName(string username)
        {
            Customer customer = _customerRepository.ReadByUsername(username);
            return customer != null ? customer.FullName : username;
        }
    }
}
