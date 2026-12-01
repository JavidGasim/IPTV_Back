using IPTV_DataAccess.Data;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Concretes
{
    public class TimezonesDAL : ITimezonesDAL
    {
        private readonly AppDbContext _context;

        public TimezonesDAL(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Timezones>> GetAllTimezonesAsync()
        {
            return await _context.Timezones
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Timezones?> GetTimezoneByIdAsync(string id)
        {
            return await _context.Timezones
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpsertRangeAsync(List<Timezones> timezones)
        {
            if (timezones == null || timezones.Count == 0)
                return;

            timezones = timezones
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .GroupBy(x => x.Id, StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();

            var incomingIds = timezones
                .Select(x => x.Id)
                .ToList();

            var existingTimezones = await _context.Timezones
                .Where(x => incomingIds.Contains(x.Id))
                .ToListAsync();

            var existingDictionary = existingTimezones
                .ToDictionary(x => x.Id, StringComparer.OrdinalIgnoreCase);

            foreach (var item in timezones)
            {
                if (existingDictionary.TryGetValue(item.Id, out var existing))
                {
                    existing.UtcOffset = item.UtcOffset;
                    existing.CountryCodes = item.CountryCodes;
                }
                else
                {
                    _context.Timezones.Add(item);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
