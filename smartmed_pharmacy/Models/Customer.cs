namespace smartmed_pharmacy.Models

{

    /// <summary>

    /// OOP - Inheritance: Customer extends AccountProfile with login and contact details.

    /// Encapsulates customer data used in Create, Read, Update, Delete operations.

    /// </summary>

    public class Customer : AccountProfile

    {

        public string Username { get; set; }

        public string PhoneNumber { get; set; }

        public string Address { get; set; }

        public string Password { get; set; }

        public string ProfileImagePath { get; set; }

        // OOP - Encapsulation: account status for admin control (Active / Blocked)
        public string Status { get; set; } = "Active";



        public Customer()

        {

        }



        public Customer(string fullName, string username, string email, string phoneNumber, string password)

        {

            FullName = fullName;

            Username = username;

            Email = email;

            PhoneNumber = phoneNumber;

            Password = password;

        }



        /// <summary>Converts this customer into a login account (Customer role).</summary>

        public UserAccount ToUserAccount()

        {

            return new UserAccount(Username, Password, UserRole.Customer);

        }

    }

}

