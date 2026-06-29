namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: admin account data used on the Settings page.
    /// </summary>
    public class Admin
    {
        public int AdminID { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public string Role { get; set; }

        // OOP - Encapsulation: login username links admin record to session
        public string Username { get; set; }

        // OOP - Encapsulation: phone shown and updated on profile settings
        public string Phone { get; set; }

        // OOP - Encapsulation: Active or Blocked for super-admin management
        public string Status { get; set; } = "Active";
    }
}
