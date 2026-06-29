using System;
using System.Linq;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Repositories;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Encapsulation: handles login for customers and admin staff accounts.
    /// </summary>
    public class AuthenticationService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IAdminRepository _adminRepository;

        public AuthenticationService()
        {
            _customerRepository = PharmacyDataStore.CustomerRepository;
            _adminRepository = PharmacyDataStore.AdminRepository;
        }

        public UserAccount Authenticate(string username, string password, UserRole selectedRole)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentException("Username is required.", nameof(username));
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Password is required.", nameof(password));
            }

            if (selectedRole == UserRole.Customer)
            {
                Customer registeredCustomer = _customerRepository.ReadByUsername(username.Trim());

                if (registeredCustomer != null && registeredCustomer.Password == password)
                {
                    // OOP - Encapsulation: blocked accounts cannot log in
                    if (Helpers.CustomerStatusHelper.IsBlocked(registeredCustomer.Status))
                    {
                        throw new UnauthorizedAccessException("This account has been blocked by admin.");
                    }

                    return registeredCustomer.ToUserAccount();
                }
            }

            // OOP - Polymorphism: admin login reads from IAdminRepository
            Admin admin = _adminRepository.ReadByUsername(username.Trim());
            if (admin != null && admin.Password == password)
            {
                if (Helpers.AdminStatusHelper.IsBlocked(admin.Status))
                {
                    throw new UnauthorizedAccessException("This admin account has been blocked by super admin.");
                }

                UserRole adminRole = ParseAdminRole(admin.Role);
                if (adminRole != selectedRole)
                {
                    throw new UnauthorizedAccessException(
                        "The selected login role does not match this account.");
                }

                return new UserAccount(admin.Username, admin.Password, adminRole);
            }

            throw new UnauthorizedAccessException("Invalid username or password.");
        }

        private static UserRole ParseAdminRole(string role)
        {
            if (string.Equals(role, "Super Admin", StringComparison.OrdinalIgnoreCase))
            {
                return UserRole.SuperAdmin;
            }

            return UserRole.Admin;
        }
    }
}
