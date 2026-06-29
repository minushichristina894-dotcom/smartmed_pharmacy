namespace smartmed_pharmacy.Helpers
{
    /// <summary>
    /// OOP - Encapsulation: central stock alert rules for admin medicine page.
    /// Example: Current Stock = 10, Minimum = 50 → "LOW STOCK — Need 40 more"
    /// </summary>
    public static class StockStatusHelper
    {
        /// <summary>OOP - Abstraction: one place for LOW / GOOD status text.</summary>
        public static string GetStockStatus(int currentStock, int minimumStock)
        {
            if (currentStock < minimumStock)
            {
                return "LOW 🔴";
            }

            return "GOOD 🟢";
        }

        public static string GetLowStockMessage(int currentStock, int minimumStock)
        {
            if (currentStock < minimumStock)
            {
                int needMore = minimumStock - currentStock;
                return "⚠ LOW STOCK\nNeed " + needMore + " more";
            }

            return "Stock level is healthy.";
        }
    }
}
