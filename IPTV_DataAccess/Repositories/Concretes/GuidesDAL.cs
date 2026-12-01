using IPTV_DataAccess.Data;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Concretes
{
    public class GuidesDAL : IGuidesDAL
    {
        private readonly AppDbContext _context;

        public GuidesDAL(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Guides>> GetAllGuidesAsync()
        {
            return await _context.Guides
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Guides?> GetGuideByIdAsync(string id)
        {
            return await _context.Guides
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpsertRangeAsync(List<Guides> guides)
        {
            if (guides == null || guides.Count == 0)
                return;

            guides = guides
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .GroupBy(x => x.Id, StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();

            var incomingIds = guides.Select(x => x.Id).ToList();

            // Mövcud Channel ID-lərini yoxlayırıq
            var channelIds = guides
                .Where(x => !string.IsNullOrWhiteSpace(x.ChannelId))
                .Select(x => x.ChannelId!)
                .Distinct()
                .ToList();

            var existingChannelIds = await _context.Channels
                .Where(x => channelIds.Contains(x.Id))
                .Select(x => x.Id)
                .ToHashSetAsync();

            // Mövcud Feed ID-lərini yoxlayırıq
            var feedIds = guides
                .Where(x => !string.IsNullOrWhiteSpace(x.FeedId))
                .Select(x => x.FeedId!)
                .Distinct()
                .ToList();

            var existingFeedIds = await _context.Feeds
                .Where(x => feedIds.Contains(x.Id))
                .Select(x => x.Id)
                .ToHashSetAsync();

            var existingGuides = await _context.Guides
                .Where(x => incomingIds.Contains(x.Id))
                .ToListAsync();

            var existingDictionary = existingGuides
                .ToDictionary(x => x.Id, StringComparer.OrdinalIgnoreCase);

            foreach (var guide in guides)
            {
                guide.ChannelId =
                    guide.ChannelId != null &&
                    existingChannelIds.Contains(guide.ChannelId)
                        ? guide.ChannelId
                        : null;

                guide.FeedId =
                    guide.FeedId != null &&
                    existingFeedIds.Contains(guide.FeedId)
                        ? guide.FeedId
                        : null;

                if (existingDictionary.TryGetValue(guide.Id, out var existing))
                {
                    existing.ChannelId = guide.ChannelId;
                    existing.FeedId = guide.FeedId;
                    existing.Site = guide.Site;
                    existing.SiteId = guide.SiteId;
                    existing.SiteName = guide.SiteName;
                    existing.Lang = guide.Lang;
                    existing.Sources = guide.Sources;
                }
                else
                {
                    _context.Guides.Add(guide);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
