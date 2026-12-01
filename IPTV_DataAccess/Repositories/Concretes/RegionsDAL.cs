using IPTV_DataAccess.Data;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Concretes
{
    public class RegionsDAL : IRegionsDAL
    {
        private readonly AppDbContext _context;

        public RegionsDAL(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Regions>> GetAllRegionsAsync()
        {
            return await _context.Regions
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Regions?> GetRegionByIdAsync(string id)
        {
            return await _context.Regions
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpsertRangeAsync(List<Regions> regions)
        {
            if (regions == null || regions.Count == 0)
                return;

            regions = regions
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .GroupBy(x => x.Id, StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();

            var incomingIds = regions
                .Select(x => x.Id)
                .ToList();

            var existingRegions = await _context.Regions
                .Where(x => incomingIds.Contains(x.Id))
                .ToListAsync();

            var existingDictionary = existingRegions
                .ToDictionary(x => x.Id, StringComparer.OrdinalIgnoreCase);

            foreach (var item in regions)
            {
                if (existingDictionary.TryGetValue(item.Id, out var existing))
                {
                    existing.Code = item.Code;
                    existing.Name = item.Name;
                    existing.CountryCodes = item.CountryCodes;
                }
                else
                {
                    _context.Regions.Add(item);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
