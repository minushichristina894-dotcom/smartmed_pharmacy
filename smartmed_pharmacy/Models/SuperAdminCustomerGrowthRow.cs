namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: customer growth row for business summary report.
    /// </summary>
    public class SuperAdminCustomerGrowthRow
    {
        public string Month { get; set; }

        public int NewCustomers { get; set; }

        public int TotalCustomers { get; set; }

        public string GrowthRate { get; set; }
    }
}
