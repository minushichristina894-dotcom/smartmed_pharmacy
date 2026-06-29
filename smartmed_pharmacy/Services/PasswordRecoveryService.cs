using System;
using System.Text.RegularExpressions;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Repositories;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Service class: handles forgot-password logic using the customer repository.
    /// </summary>
    public class PasswordRecoveryService
    {
        private readonly ICustomerRepository _repository;

        public PasswordRecoveryService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// READ + UPDATE - verify account, then save the new password.
        /// </summary>
        public bool RecoverPassword(string username, string email, string newPassword, string confirmPassword)
        {
            Customer customer = FindVerifiedCustomer(username, email);
            ValidateNewPassword(newPassword, confirmPassword);

            customer.Password = newPassword;

            bool updated = _repository.Update(customer);

            if (!updated)
            {
                throw new InvalidOperationException("Password reset failed. Please try again.");
            }

            return true;
        }

        /// <summary>
        /// READ - find customer and check username + email match.
        /// </summary>
        private Customer FindVerifiedCustomer(string username, string email)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentException("Username is required.");
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Email is required.");
            }

            if (!Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                throw new ArgumentException("Please enter a valid email address.");
            }

            Customer customer = _repository.ReadByUsername(username.Trim());

            if (customer == null)
            {
                throw new InvalidOperationException("No account found with this username.");
            }

            if (!customer.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Username and email do not match our records.");
            }

            return customer;
        }

        private static void ValidateNewPassword(string newPassword, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword))
            {
                throw new ArgumentException("New Password is required.");
            }

            if (newPassword.Length < 6)
            {
                throw new ArgumentException("New Password must be at least 6 characters.");
            }

            if (newPassword != confirmPassword)
            {
                throw new ArgumentException("New Password and Confirm Password do not match.");
            }
        }
    }
}
