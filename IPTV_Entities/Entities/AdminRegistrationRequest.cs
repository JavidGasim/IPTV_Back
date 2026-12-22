using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Entities.Entities
{
    public class AdminRegistrationRequest
    {
        public int Id { get; set; }

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string ApprovalCodeHash { get; set; } = string.Empty;

        public DateTime ApprovalCodeExpiresAtUtc { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public DateTime? ReviewedAtUtc { get; set; }

        public string? ReviewedBy { get; set; }
    }
}
