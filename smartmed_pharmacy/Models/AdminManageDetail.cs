namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: admin detail fields used on the manage-admins form.
    /// </summary>
    public class AdminManageDetail
    {
        public int AdminId { get; set; }

        public string Username { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public string Role { get; set; }

        public string Status { get; set; }
    }
}
