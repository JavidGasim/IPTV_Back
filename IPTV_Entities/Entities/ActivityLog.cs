using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Entities.Entities
{
    public class ActivityLog
    {
        public long Id { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public string? IpAddress { get; set; }

        public string? Country { get; set; }

        public string? City { get; set; }

        public string Platform { get; set; } = "Unknown";

        public string? UserAgent { get; set; }

        public string Action { get; set; } = string.Empty;

        public string? SearchQuery { get; set; }
    }
}
