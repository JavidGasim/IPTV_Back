using IPTV_Business.Services.Abstracts;
using IPTV_DataAccess.Data;
using IPTV_Entities.Entities;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace IPTV_Business.Services.Concretes
{
    public class AdminService : IAdminService
    {
        private readonly AppDbContext _context;
        private readonly IAdminPasswordService _passwordService;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly IJwtService _jwtService;

        public AdminService(
            AppDbContext context,
            IAdminPasswordService passwordService,
            IEmailService emailService,
            IConfiguration configuration,
            IJwtService jwtService)
        {
            _context = context;
            _passwordService = passwordService;
            _emailService = emailService;
            _configuration = configuration;
            _jwtService = jwtService;
        }

        public async Task RegisterAsync(string email, string password)
        {
            email = email.Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                password.Length < 8)
            {
                throw new ArgumentException("Invalid email or password.");
            }

            if (await _context.AdminUsers.AnyAsync(x => x.Email == email))
                throw new InvalidOperationException("Account already exists.");

            var existingRequest = await _context.AdminRegistrationRequests
                .FirstOrDefaultAsync(x => x.Email == email && x.Status == "Pending");

            if (existingRequest != null)
                throw new InvalidOperationException("A pending request already exists.");

            var ownerEmail = _configuration["AdminSettings:OwnerEmail"];

            if (string.IsNullOrWhiteSpace(ownerEmail))
                throw new InvalidOperationException("Owner email is not configured.");

            var code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();

            var request = new AdminRegistrationRequest
            {
                Email = email,
                PasswordHash = _passwordService.HashPassword(password),
                ApprovalCodeHash = Convert.ToHexString(
                    SHA256.HashData(Encoding.UTF8.GetBytes(code))),
                ApprovalCodeExpiresAtUtc = DateTime.UtcNow.AddMinutes(10),
                Status = "Pending"
            };

            _context.AdminRegistrationRequests.Add(request);
            await _context.SaveChangesAsync();

            try
            {
                await _emailService.SendAsync(
                    ownerEmail,
                    "IPTV Admin Registration Approval",
                    $"""
                    <h2>New Admin Registration</h2>
                    <p>Email: {System.Net.WebUtility.HtmlEncode(email)}</p>
                    <p>Approval code: <strong>{code}</strong></p>
                    <p>This code expires in 10 minutes.</p>
                    """);
            }
            catch
            {
                _context.AdminRegistrationRequests.Remove(request);
                await _context.SaveChangesAsync();
                throw;
            }
        }

        public async Task<bool> ApproveRegistrationAsync(
            string email,
            string approvalCode)
        {
            email = email.Trim().ToLowerInvariant();

            var request = await _context.AdminRegistrationRequests
                .FirstOrDefaultAsync(x =>
                    x.Email == email &&
                    x.Status == "Pending");

            if (request == null ||
                request.ApprovalCodeExpiresAtUtc < DateTime.UtcNow)
                return false;

            var suppliedHash = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(approvalCode)));

            if (!CryptographicOperations.FixedTimeEquals(
                Convert.FromHexString(request.ApprovalCodeHash),
                Convert.FromHexString(suppliedHash)))
                return false;

            if (await _context.AdminUsers.AnyAsync(x => x.Email == email))
                return false;

            _context.AdminUsers.Add(new AdminUser
            {
                Email = email,
                PasswordHash = request.PasswordHash,
                Role = "Admin",
                IsActive = true,
                IsOwner = false
            });

            request.Status = "Approved";
            request.ReviewedAtUtc = DateTime.UtcNow;
            request.ReviewedBy = "Owner";

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task RejectRegistrationAsync(string email)
        {
            email = email.Trim().ToLowerInvariant();

            var request = await _context.AdminRegistrationRequests
                .FirstOrDefaultAsync(x =>
                    x.Email == email &&
                    x.Status == "Pending");

            if (request == null)
                throw new InvalidOperationException("Request not found.");

            request.Status = "Rejected";
            request.ReviewedAtUtc = DateTime.UtcNow;
            request.ReviewedBy = "Owner";

            await _context.SaveChangesAsync();
        }

        public async Task<string?> LoginAsync(string email, string password)
        {
            email = email.Trim().ToLowerInvariant();

            var admin = await _context.AdminUsers
                .FirstOrDefaultAsync(x =>
                    x.Email == email &&
                    x.IsActive);

            if (admin == null)
                return null;

            var isPasswordValid = _passwordService.VerifyPassword(
                password,
                admin.PasswordHash);

            if (!isPasswordValid)
                return null;

            var role = admin.IsOwner ? "Owner" : "Admin";

            return _jwtService.GenerateToken(admin.Email, role);
        }

        public async Task EnsureOwnerExistsAsync()
        {
            var ownerEmail = _configuration["AdminSettings:OwnerEmail"];
            var ownerPassword = _configuration["AdminSettings:OwnerPassword"];

            if (string.IsNullOrWhiteSpace(ownerEmail) ||
                string.IsNullOrWhiteSpace(ownerPassword))
            {
                throw new InvalidOperationException(
                    "Owner credentials are not configured.");
            }

            ownerEmail = ownerEmail.Trim().ToLowerInvariant();

            var existingOwner = await _context.AdminUsers
                .AnyAsync(x => x.IsOwner);

            if (existingOwner)
                return;

            var existingUser = await _context.AdminUsers
                .FirstOrDefaultAsync(x => x.Email == ownerEmail);

            if (existingUser != null)
            {
                throw new InvalidOperationException(
                    "Owner email already belongs to another account.");
            }

            var owner = new AdminUser
            {
                Email = ownerEmail,
                PasswordHash = _passwordService.HashPassword(ownerPassword),
                Role = "Owner",
                IsActive = true,
                IsOwner = true
            };

            _context.AdminUsers.Add(owner);

            await _context.SaveChangesAsync();
        }

        public async Task<List<AdminRegistrationRequest>> GetPendingRequestsAsync()
        {
            return await _context.AdminRegistrationRequests
                .Where(x => x.Status == "Pending")
                .OrderBy(x => x.CreatedAtUtc)
                .Select(x => new AdminRegistrationRequest
                {
                    Id = x.Id,
                    Email = x.Email,
                    Status = x.Status,
                    CreatedAtUtc = x.CreatedAtUtc
                })
                .ToListAsync();
        }
    }
}
