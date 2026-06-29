namespace smartmed_pharmacy.Helpers
{
    /// <summary>
    /// OOP - Encapsulation: central account status rules for admin customer page.
    /// </summary>
    public static class CustomerStatusHelper
    {
        /// <summary>OOP - Abstraction: one place for Active / Blocked display text.</summary>
        public static string GetStatusDisplay(string status)
        {
            if (string.Equals(status, "Blocked", System.StringComparison.OrdinalIgnoreCase))
            {
                return "Blocked 🔴";
            }

            return "Active 🟢";
        }

        public static bool IsBlocked(string status)
        {
            return string.Equals(status, "Blocked", System.StringComparison.OrdinalIgnoreCase);
        }
    }

}
