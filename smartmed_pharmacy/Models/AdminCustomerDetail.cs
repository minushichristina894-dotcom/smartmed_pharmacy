namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: customer input/output for admin view and update form.
    /// </summary>
    public class AdminCustomerDetail
    {
        public int CustomerId { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Status { get; set; }
    }

}
