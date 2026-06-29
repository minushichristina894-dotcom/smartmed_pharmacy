namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: one recent activity line on the super-admin dashboard.
    /// </summary>
    public class SystemActivity
    {
        public string Message { get; set; }

        public string Category { get; set; }

        public string DisplayLine
        {
            get { return "✔ " + Message; }
        }
    }
}
