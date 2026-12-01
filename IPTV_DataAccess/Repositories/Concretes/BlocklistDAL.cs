using IPTV_DataAccess.Data;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Concretes
{
    public class BlocklistDAL : IBlocklistDAL
    {
        private readonly AppDbContext _context;

        public BlocklistDAL(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Blocklist>> GetAllBlocklistAsync()
        {
            return await _context.Blocklists
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Blocklist?> GetBlocklistByIdAsync(string id)
        {
            return await _context.Blocklists
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpsertRangeAsync(List<Blocklist> blocklist)
        {
            if (blocklist == null || blocklist.Count == 0)
                return;

            blocklist = blocklist
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .GroupBy(x => x.Id, StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();

            var incomingIds = blocklist.Select(x => x.Id).ToList();

            // Mövcud Channel ID-lərini yoxlayırıq
            var channelIds = blocklist
                .Where(x => !string.IsNullOrWhiteSpace(x.ChannelId))
                .Select(x => x.ChannelId)
                .Distinct()
                .ToList();

            var existingChannelIds = await _context.Channels
                .Where(x => channelIds.Contains(x.Id))
                .Select(x => x.Id)
                .ToHashSetAsync();

            var existingBlocklist = await _context.Blocklists
                .Where(x => incomingIds.Contains(x.Id))
                .ToListAsync();

            var existingDictionary = existingBlocklist
                .ToDictionary(x => x.Id, StringComparer.OrdinalIgnoreCase);

            foreach (var item in blocklist)
            {
                // Mövcud olmayan Channel əlaqəsini null edirik
                if (!existingChannelIds.Contains(item.ChannelId))
                    item.ChannelId = null!;

                if (existingDictionary.TryGetValue(item.Id, out var existing))
                {
                    existing.ChannelId = item.ChannelId;
                    existing.Reason = item.Reason;
                    existing.Ref = item.Ref;
                }
                else
                {
                    _context.Blocklists.Add(item);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
