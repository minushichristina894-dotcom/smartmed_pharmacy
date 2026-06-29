using System;

namespace smartmed_pharmacy.Models
{
    /// <summary>
    /// OOP - Abstraction + Inheritance: base profile fields shared by account types.
    /// </summary>
    public abstract class AccountProfile
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public DateTime MemberSince { get; set; } = DateTime.Now;

        public virtual string DisplayAccountId
        {
            get { return "C" + Id.ToString("000"); }
        }

        public virtual string DisplayMemberSince
        {
            get { return MemberSince.Year.ToString(); }
        }
    }
}
