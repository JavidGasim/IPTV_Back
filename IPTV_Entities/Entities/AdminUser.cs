using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Entities.Entities
{
    public class AdminUser
    {
        public int Id { get; set; }

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string Role { get; set; } = "Admin";

        public bool IsActive { get; set; }

        public bool IsOwner { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
