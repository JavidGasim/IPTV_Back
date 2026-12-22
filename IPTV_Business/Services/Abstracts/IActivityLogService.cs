using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Abstracts
{
    public interface IActivityLogService
    {
        Task LogAsync(
            string? ipAddress,
            string? country,
            string? city,
            string platform,
            string action,
            string? userAgent = null,
            string? searchQuery = null
        );
    }
}
