using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Abstracts
{
    public interface IActivityQueryService
    {
        Task<(IReadOnlyList<ActivityLog> Items, int TotalCount)> GetLogsAsync(
            int page,
            int pageSize,
            string? platform,
            DateTime? from,
            DateTime? to,
            string? ipAddress,
            string? country,
            string? city);
    }
}
