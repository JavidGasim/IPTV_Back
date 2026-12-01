using IPTV_DataAccess.Data;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Concretes
{
    public class LogosDAL : ILogosDAL
    {
        private readonly AppDbContext _context;

        public LogosDAL(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Logos>> GetAllLogosAsync()
        {
            return await _context.Logos
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Logos?> GetLogoByIdAsync(string id)
        {
            return await _context.Logos
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpsertRangeAsync(List<Logos> logos)
        {
            if (logos == null || logos.Count == 0)
                return;

            logos = logos
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .GroupBy(x => x.Id, StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();

            var incomingIds = logos
                .Select(x => x.Id)
                .ToList();

            var existingLogos = await _context.Logos
                .Where(x => incomingIds.Contains(x.Id))
                .ToListAsync();

            var existingDictionary = existingLogos
                .ToDictionary(x => x.Id, StringComparer.OrdinalIgnoreCase);

            foreach (var logo in logos)
            {
                if (existingDictionary.TryGetValue(logo.Id, out var existing))
                {
                    existing.ChannelId = logo.ChannelId;
                    existing.FeedId = logo.FeedId;
                    existing.InUse = logo.InUse;
                    existing.Tags = logo.Tags;
                    existing.Width = logo.Width;
                    existing.Height = logo.Height;
                    existing.Format = logo.Format;
                    existing.Url = logo.Url;
                }
                else
                {
                    _context.Logos.Add(logo);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
