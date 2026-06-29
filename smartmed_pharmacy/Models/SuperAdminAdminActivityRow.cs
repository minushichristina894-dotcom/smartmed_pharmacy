namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Encapsulation: one admin row in the Admin Activity system report.
    /// </summary>
    public class SuperAdminAdminActivityRow
    {
        public string AdminName { get; set; }

        public string Role { get; set; }

        public string Status { get; set; }

        public int ActionsHandled { get; set; }

        public string DisplayStatus
        {
            get { return Helpers.AdminStatusHelper.GetDisplayStatus(Status); }
        }
    }
}
