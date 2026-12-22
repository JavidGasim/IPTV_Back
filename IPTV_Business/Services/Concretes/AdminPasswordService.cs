using IPTV_Business.Services.Abstracts;
using IPTV_Entities.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Concretes
{
    public class AdminPasswordService : IAdminPasswordService
    {
        private readonly PasswordHasher<AdminUser> _passwordHasher = new();

        public string HashPassword(string password)
        {
            return _passwordHasher.HashPassword(null!, password);
        }

        public bool VerifyPassword(string password, string passwordHash)
        {
            var result = _passwordHasher.VerifyHashedPassword(
                null!,
                passwordHash,
                password
            );

            return result != PasswordVerificationResult.Failed;
        }
    }
}
