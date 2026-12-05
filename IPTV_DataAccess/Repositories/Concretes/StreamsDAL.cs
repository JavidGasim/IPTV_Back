using IPTV_DataAccess.Data;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Concretes
{
    public class StreamsDAL : IStreamsDAL
    {
        private readonly AppDbContext _context;

        public StreamsDAL(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Streams>> GetAllStreamsAsync()
        {
            return await _context.Streams
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Streams?> GetStreamByIdAsync(string id)
        {
            return await _context.Streams
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Streams>> GetStreamsByChannelAsync(string channelId)
        {
            return await _context.Streams
                .AsNoTracking()
                .Where(x => x.ChannelId == channelId)
                .ToListAsync();
        }

        public async Task<List<Streams>> GetStreamsByCategoryAsync(string categoryId)
        {
            return await _context.Streams
                .AsNoTracking()
                .Where(x => x.Channel != null &&
                            x.Channel.Categories.Any(c => c.Id == categoryId))
                .ToListAsync();
        }

        public async Task<List<Streams>> GetStreamsByCountryAsync(string countryCode)
        {
            return await _context.Streams
                .AsNoTracking()
                .Where(x => x.Channel != null &&
                            x.Channel.CountryCode == countryCode)
                .ToListAsync();
        }

        public async Task<List<Streams>> GetStreamsByRegionAsync(string regionCode)
        {
            var countryCodes = await _context.Regions
                .AsNoTracking()
                .Where(x => x.Code == regionCode)
                .SelectMany(x => x.Countries.Select(c => c.Code))
                .ToListAsync();

            if (countryCodes.Count == 0)
                return new List<Streams>();

            return await _context.Streams
                .AsNoTracking()
                .Where(x => x.Channel != null &&
                            countryCodes.Contains(x.Channel.CountryCode))
                .ToListAsync();
        }

        public async Task<List<Streams>> GetBlocklistedStreamsAsync()
        {
            return await _context.Streams
                .AsNoTracking()
                .Where(x => x.ChannelId != null &&
                            _context.Blocklists.Any(b => b.ChannelId == x.ChannelId))
                .ToListAsync();
        }

        public async Task UpsertRangeAsync(List<Streams> streams)
        {
            if (streams == null || streams.Count == 0)
                return;

            streams = streams
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .GroupBy(x => x.Id, StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();

            var incomingIds = streams.Select(x => x.Id).ToList();

            // Mövcud Channel ID-lərini yoxlayırıq
            var channelIds = streams
                .Where(x => !string.IsNullOrWhiteSpace(x.ChannelId))
                .Select(x => x.ChannelId!)
                .Distinct()
                .ToList();

            var existingChannelIds = await _context.Channels
                .Where(x => channelIds.Contains(x.Id))
                .Select(x => x.Id)
                .ToHashSetAsync();

            // Mövcud Feed ID-lərini yoxlayırıq
            var feedIds = streams
                .Where(x => !string.IsNullOrWhiteSpace(x.FeedId))
                .Select(x => x.FeedId!)
                .Distinct()
                .ToList();

            var existingFeedIds = await _context.Feeds
                .Where(x => feedIds.Contains(x.Id))
                .Select(x => x.Id)
                .ToHashSetAsync();

            var existingStreams = await _context.Streams
                .Where(x => incomingIds.Contains(x.Id))
                .ToListAsync();

            var existingDictionary = existingStreams
                .ToDictionary(x => x.Id, StringComparer.OrdinalIgnoreCase);

            foreach (var stream in streams)
            {
                // Mövcud olmayan əlaqələri null edirik
                stream.ChannelId =
                    stream.ChannelId != null &&
                    existingChannelIds.Contains(stream.ChannelId)
                        ? stream.ChannelId
                        : null;

                stream.FeedId =
                    stream.FeedId != null &&
                    existingFeedIds.Contains(stream.FeedId)
                        ? stream.FeedId
                        : null;

                if (existingDictionary.TryGetValue(stream.Id, out var existing))
                {
                    existing.ChannelId = stream.ChannelId;
                    existing.FeedId = stream.FeedId;
                    existing.Title = stream.Title;
                    existing.Url = stream.Url;
                    existing.Referrer = stream.Referrer;
                    existing.UserAgent = stream.UserAgent;
                    existing.Quality = stream.Quality;
                    existing.Labels = stream.Labels;
                }
                else
                {
                    _context.Streams.Add(stream);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
