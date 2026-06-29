using System;
using System.Collections.Generic;
using System.Linq;
using smartmed_pharmacy.Helpers;
using smartmed_pharmacy.Models;
using smartmed_pharmacy.Repositories;

namespace smartmed_pharmacy.Services
{
    /// <summary>
    /// OOP - Polymorphism: concrete super-admin service for admin account CRUD.
    /// </summary>
    public class SuperAdminAdminService : ISuperAdminAdminService
    {
        private readonly IAdminRepository _adminRepository;

        public SuperAdminAdminService(IAdminRepository adminRepository)
        {
            _adminRepository = adminRepository;
        }

        public List<AdminManageRow> SearchAdmins(string searchText)
        {
            IEnumerable<Admin> query = _adminRepository.ReadAll()
                .OrderBy(admin => admin.AdminID);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string term = searchText.Trim();
                query = query.Where(admin =>
                    admin.AdminID.ToString().IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    admin.Name.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    admin.Email.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    admin.Username.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            return query.Select(ToManageRow).ToList();
        }

        public AdminManageDetail GetAdminDetail(int adminId)
        {
            Admin admin = _adminRepository.ReadById(adminId);
            if (admin == null)
            {
                return null;
            }

            return ToManageDetail(admin);
        }

        public int CreateAdmin(AdminManageDetail detail)
        {
            ValidateDetail(detail, isCreate: true);

            if (_adminRepository.ReadByUsername(detail.Username) != null)
            {
                throw new InvalidOperationException("Username already exists. Choose a different username.");
            }

            Admin admin = new Admin
            {
                Username = detail.Username.Trim().ToLowerInvariant(),
                Name = detail.FullName.Trim(),
                Email = detail.Email.Trim(),
                Password = detail.Password,
                Role = detail.Role,
                Status = detail.Status,
                Phone = string.Empty
            };

            return _adminRepository.Create(admin).AdminID;
        }

        public void UpdateAdmin(AdminManageDetail detail)
        {
            ValidateDetail(detail, isCreate: false);

            Admin existing = _adminRepository.ReadById(detail.AdminId);
            if (existing == null)
            {
                throw new InvalidOperationException("Admin account not found.");
            }

            if (string.Equals(existing.Role, "Super Admin", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(detail.Role, "Super Admin", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Super Admin role cannot be changed.");
            }

            Admin usernameOwner = _adminRepository.ReadByUsername(detail.Username);
            if (usernameOwner != null && usernameOwner.AdminID != detail.AdminId)
            {
                throw new InvalidOperationException("Username already exists for another admin.");
            }

            existing.Username = detail.Username.Trim().ToLowerInvariant();
            existing.Name = detail.FullName.Trim();
            existing.Email = detail.Email.Trim();
            existing.Role = detail.Role;
            existing.Status = detail.Status;

            if (!string.IsNullOrWhiteSpace(detail.Password))
            {
                existing.Password = detail.Password;
            }

            _adminRepository.Update(existing);
        }

        public void DeleteAdmin(int adminId, string loggedInSuperAdminUsername)
        {
            Admin admin = _adminRepository.ReadById(adminId);
            if (admin == null)
            {
                throw new InvalidOperationException("Admin account not found.");
            }

            if (string.Equals(admin.Username, loggedInSuperAdminUsername, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("You cannot delete your own super-admin account.");
            }

            if (string.Equals(admin.Role, "Super Admin", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Super Admin account cannot be deleted.");
            }

            _adminRepository.Delete(adminId);
        }

        public List<string> GetRoleOptions()
        {
            return new List<string> { "Admin", "Super Admin" };
        }

        public List<string> GetStatusOptions()
        {
            return new List<string> { "Active", "Blocked" };
        }

        private static void ValidateDetail(AdminManageDetail detail, bool isCreate)
        {
            if (detail == null)
            {
                throw new ArgumentNullException(nameof(detail));
            }

            if (string.IsNullOrWhiteSpace(detail.FullName))
            {
                throw new ArgumentException("Full name is required.");
            }

            if (string.IsNullOrWhiteSpace(detail.Email))
            {
                throw new ArgumentException("Email is required.");
            }

            if (string.IsNullOrWhiteSpace(detail.Username))
            {
                throw new ArgumentException("Username is required.");
            }

            if (isCreate && string.IsNullOrWhiteSpace(detail.Password))
            {
                throw new ArgumentException("Password is required for a new admin.");
            }

            if (!string.IsNullOrWhiteSpace(detail.Password) && detail.Password.Length < 6)
            {
                throw new ArgumentException("Password must be at least 6 characters.");
            }

            if (string.IsNullOrWhiteSpace(detail.Role))
            {
                throw new ArgumentException("Role is required.");
            }

            if (string.IsNullOrWhiteSpace(detail.Status))
            {
                throw new ArgumentException("Status is required.");
            }
        }

        private static AdminManageRow ToManageRow(Admin admin)
        {
            return new AdminManageRow
            {
                Id = admin.AdminID,
                Name = admin.Name,
                Email = admin.Email,
                Username = admin.Username,
                Status = AdminStatusHelper.GetDisplayStatus(admin.Status)
            };
        }

        private static AdminManageDetail ToManageDetail(Admin admin)
        {
            return new AdminManageDetail
            {
                AdminId = admin.AdminID,
                Username = admin.Username,
                FullName = admin.Name,
                Email = admin.Email,
                Password = string.Empty,
                Role = admin.Role,
                Status = admin.Status
            };
        }
    }
}
