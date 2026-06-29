using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Repositories;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Polymorphism: concrete profile service that validates and updates customer data.
    /// </summary>
    public class CustomerProfileService : ICustomerProfileService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly string _profileImageFolder;

        public CustomerProfileService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
            _profileImageFolder = Path.Combine(Application.StartupPath, "ProfileImages");

            if (!Directory.Exists(_profileImageFolder))
            {
                Directory.CreateDirectory(_profileImageFolder);
            }
        }

        public Customer GetProfile(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentException("Username is required.");
            }

            Customer customer = _customerRepository.ReadByUsername(username.Trim());

            if (customer == null)
            {
                throw new InvalidOperationException("Customer profile not found. Please register first.");
            }

            return customer;
        }

        public bool UpdateProfile(Customer customer)
        {
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer));
            }

            ValidateProfile(customer);
            return _customerRepository.Update(customer);
        }

        public string SaveProfileImage(string sourceImagePath, int customerId)
        {
            if (string.IsNullOrWhiteSpace(sourceImagePath) || !File.Exists(sourceImagePath))
            {
                throw new InvalidOperationException("Please choose a valid profile image.");
            }

            string extension = Path.GetExtension(sourceImagePath);
            string fileName = "profile_" + customerId + extension;
            string destinationPath = Path.Combine(_profileImageFolder, fileName);
            File.Copy(sourceImagePath, destinationPath, true);
            return destinationPath;
        }

        private static void ValidateProfile(Customer customer)
        {
            if (string.IsNullOrWhiteSpace(customer.FullName))
            {
                throw new ArgumentException("Name is required.");
            }

            if (string.IsNullOrWhiteSpace(customer.Email))
            {
                throw new ArgumentException("Email is required.");
            }

            if (!Regex.IsMatch(customer.Email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                throw new ArgumentException("Please enter a valid email address.");
            }

            if (string.IsNullOrWhiteSpace(customer.PhoneNumber))
            {
                throw new ArgumentException("Phone number is required.");
            }

            if (string.IsNullOrWhiteSpace(customer.Address))
            {
                throw new ArgumentException("Address is required.");
            }

            if (string.IsNullOrWhiteSpace(customer.Password))
            {
                throw new ArgumentException("Password is required.");
            }

            if (customer.Password.Length < 6)
            {
                throw new ArgumentException("Password must be at least 6 characters.");
            }
        }
    }
}
