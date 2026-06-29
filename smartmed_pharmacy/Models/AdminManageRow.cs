namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: one admin row for super-admin DataGridView display.
    /// </summary>
    public class AdminManageRow
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string Status { get; set; }

        public string Username { get; set; }
    }
}
