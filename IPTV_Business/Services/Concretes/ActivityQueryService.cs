using IPTV_Business.Services.Abstracts;
using IPTV_DataAccess.Data;
using IPTV_Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Concretes
{
    public class ActivityQueryService : IActivityQueryService
    {
        private readonly AppDbContext _context;

        public ActivityQueryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(IReadOnlyList<ActivityLog> Items, int TotalCount)> GetLogsAsync(
            int page,
            int pageSize,
            string? platform,
            DateTime? from,
            DateTime? to,
            string? ipAddress,
            string? country,
            string? city)
        {
            var query = _context.ActivityLogs.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(platform))
                query = query.Where(x => x.Platform == platform);

            if (from.HasValue)
                query = query.Where(x => x.CreatedAtUtc >= from.Value);

            if (to.HasValue)
                query = query.Where(x => x.CreatedAtUtc < to.Value);

            if (!string.IsNullOrWhiteSpace(ipAddress))
                query = query.Where(x => x.IpAddress != null &&
                    x.IpAddress.Contains(ipAddress));

            if (!string.IsNullOrWhiteSpace(country))
                query = query.Where(x => x.Country != null &&
                    x.Country.Contains(country));

            if (!string.IsNullOrWhiteSpace(city))
                query = query.Where(x => x.City != null &&
                    x.City.Contains(city));

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(x => x.CreatedAtUtc)
                .ThenByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
