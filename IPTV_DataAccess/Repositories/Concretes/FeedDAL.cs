using IPTV_DataAccess.Data;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Concretes
{
    public class FeedDAL : IFeedsDAL
    {
        private readonly AppDbContext _context;

        public FeedDAL(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Feeds>> GetAllFeedsAsync()
        {
            return await _context.Feeds
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Feeds?> GetFeedByIdAsync(
            string channelId,
            string id)
        {
            return await _context.Feeds
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.ChannelId == channelId &&
                    x.Id == id);
        }

        public async Task UpsertRangeAsync(List<Feeds> feeds)
        {
            if (feeds == null || feeds.Count == 0)
                return;

            feeds = feeds
                .Where(x =>
                    !string.IsNullOrWhiteSpace(x.Id) &&
                    !string.IsNullOrWhiteSpace(x.ChannelId))
                .GroupBy(x => x.Id, StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();

            var incomingIds = feeds
                .Select(x => x.Id)
                .ToList();

            var existingFeeds = await _context.Feeds
                .Where(x => incomingIds.Contains(x.Id))
                .ToListAsync();

            var existingDictionary = existingFeeds
                .ToDictionary(x => x.Id, StringComparer.OrdinalIgnoreCase);

            foreach (var feed in feeds)
            {
                if (existingDictionary.TryGetValue(feed.Id, out var existing))
                {
                    existing.ChannelId = feed.ChannelId;
                    existing.Name = feed.Name;
                    existing.AltNames = feed.AltNames;
                    existing.IsMain = feed.IsMain;
                    existing.BroadcastArea = feed.BroadcastArea;
                    existing.TimezoneIds = feed.TimezoneIds;
                    existing.LanguageCodes = feed.LanguageCodes;
                    existing.Format = feed.Format;
                }
                else
                {
                    _context.Feeds.Add(feed);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
