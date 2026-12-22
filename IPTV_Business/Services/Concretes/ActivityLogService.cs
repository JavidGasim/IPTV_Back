using IPTV_Business.Services.Abstracts;
using IPTV_DataAccess.Data;
using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Concretes
{
    public class ActivityLogService : IActivityLogService
    {
        private readonly AppDbContext _context;

        public ActivityLogService(AppDbContext context)
        {
            _context = context;
        }

        public async Task LogAsync(
            string? ipAddress,
            string? country,
            string? city,
            string platform,
            string action,
            string? userAgent = null,
            string? searchQuery = null)
        {
            var activity = new ActivityLog
            {
                IpAddress = ipAddress,
                Country = country,
                City = city,
                Platform = platform,
                Action = action,
                UserAgent = userAgent,
                SearchQuery = searchQuery,
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.ActivityLogs.Add(activity);

            await _context.SaveChangesAsync();
        }
    }
}
