using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Repositories;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Service class (Business Logic Layer):
    /// uses ICustomerRepository and validates data before CRUD actions.
    /// </summary>
    public class CustomerService
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        /// <summary>CREATE - register a new customer account.</summary>
        public Customer Register(string fullName, string username, string email, string phone, string password, string confirmPassword)
        {
            ValidateRegistrationInput(fullName, username, email, phone, password, confirmPassword);

            if (_repository.ReadByUsername(username) != null)
            {
                throw new InvalidOperationException("Username is already taken. Please choose another.");
            }

            if (_repository.ReadByEmail(email) != null)
            {
                throw new InvalidOperationException("Email is already registered. Please use another email.");
            }

            Customer customer = new Customer(
                fullName.Trim(),
                username.Trim(),
                email.Trim(),
                phone.Trim(),
                password);

            return _repository.Create(customer);
        }

        /// <summary>READ - get one customer by ID.</summary>
        public Customer GetCustomer(int id)
        {
            Customer customer = _repository.Read(id);

            if (customer == null)
            {
                throw new KeyNotFoundException("Customer not found.");
            }

            return customer;
        }

        /// <summary>READ - get all registered customers.</summary>
        public List<Customer> GetAllCustomers()
        {
            return _repository.ReadAll();
        }

        /// <summary>UPDATE - change customer details.</summary>
        public bool UpdateCustomer(Customer customer)
        {
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer));
            }

            ValidateRegistrationInput(
                customer.FullName,
                customer.Username,
                customer.Email,
                customer.PhoneNumber,
                customer.Password,
                customer.Password);

            return _repository.Update(customer);
        }

        /// <summary>DELETE - remove a customer account.</summary>
        public bool DeleteCustomer(int id)
        {
            bool deleted = _repository.Delete(id);

            if (!deleted)
            {
                throw new KeyNotFoundException("Customer not found.");
            }

            return true;
        }

        private static void ValidateRegistrationInput(
            string fullName,
            string username,
            string email,
            string phone,
            string password,
            string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(fullName))
            {
                throw new ArgumentException("Full Name is required.");
            }

            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentException("Username is required.");
            }

            if (username.Trim().Length < 3)
            {
                throw new ArgumentException("Username must be at least 3 characters.");
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Email is required.");
            }

            if (!Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                throw new ArgumentException("Please enter a valid email address.");
            }

            if (string.IsNullOrWhiteSpace(phone))
            {
                throw new ArgumentException("Phone Number is required.");
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Password is required.");
            }

            if (password.Length < 6)
            {
                throw new ArgumentException("Password must be at least 6 characters.");
            }

            if (password != confirmPassword)
            {
                throw new ArgumentException("Password and Confirm Password do not match.");
            }
        }
    }
}
