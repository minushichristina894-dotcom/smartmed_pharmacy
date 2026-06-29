namespace smartmed_pharmacy.Helpers
{
    /// <summary>
    /// OOP - Encapsulation: central admin status rules for manage-admins page.
    /// </summary>
    public static class AdminStatusHelper
    {
        public static string GetDisplayStatus(string status)
        {
            if (IsBlocked(status))
            {
                return "Blocked 🔴";
            }

            return "Active 🟢";
        }

        public static bool IsBlocked(string status)
        {
            return !string.IsNullOrWhiteSpace(status) &&
                   status.Trim().Equals("Blocked", System.StringComparison.OrdinalIgnoreCase);
        }
    }
}
