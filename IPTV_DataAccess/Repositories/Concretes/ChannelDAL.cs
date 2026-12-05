using IPTV_DataAccess.Data;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.DTOs;
using IPTV_Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Concretes
{
    public class ChannelDAL : IChannelDAL
    {
        private readonly AppDbContext _context;

        public ChannelDAL(AppDbContext context)
        {
            _context = context;
        }


        public async Task<PagedResult<Channels>> GetAllChannelsAsync(
            int page,
            int pageSize,
            string? search,
            string? country,
            string? category)
        {
            var query = _context.Channels.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    x.Name.Contains(search) ||
                    x.Id.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(country))
            {
                query = query.Where(x => x.CountryCode == country);
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(x =>
                    x.CategoryIds.Contains(category));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Channels>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }


        public async Task<Channels?> GetChannelByIdAsync(string id)
        {
            return await _context.Channels
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Channels>> GetChannelsByCategoryAsync(string category)
        {
            return await _context.Channels
                .AsNoTracking()
                .Where(x => x.Categories.Any(c => c.Id == category))
                .ToListAsync();
        }

        public async Task<List<Channels>> GetChannelsByCountryAsync(string countryCode)
        {
            return await _context.Channels
                .AsNoTracking()
                .Where(x => x.CountryCode == countryCode)
                .ToListAsync();
        }



        public async Task UpsertRangeAsync(List<Channels> channels)
        {
            if (channels == null || channels.Count == 0)
                return;

            channels = channels
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .GroupBy(x => x.Id.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();

            var incomingIds = channels
                .Select(x => x.Id)
                .ToList();

            var existingChannels = await _context.Channels
                .Where(x => incomingIds.Contains(x.Id))
                .ToListAsync();

            var existingDictionary = existingChannels
                .ToDictionary(x => x.Id, StringComparer.OrdinalIgnoreCase);

            var replacementIds = channels.ToDictionary(
                x => x.Id,
                x => x.ReplacedById,
                StringComparer.OrdinalIgnoreCase
            );

            foreach (var channel in channels)
            {
                if (existingDictionary.TryGetValue(channel.Id, out var existing))
                {
                    existing.Name = channel.Name;
                    existing.AltNames = channel.AltNames;
                    existing.Network = channel.Network;
                    existing.Owners = channel.Owners;
                    existing.CountryCode = channel.CountryCode;
                    existing.CategoryIds = channel.CategoryIds;
                    existing.IsNsfw = channel.IsNsfw;
                    existing.Launched = channel.Launched;
                    existing.Closed = channel.Closed;
                    existing.Website = channel.Website;
                }
                else
                {
                    channel.ReplacedBy = null;
                    channel.ReplacedById = null;

                    _context.Channels.Add(channel);
                    existingDictionary.Add(channel.Id, channel);
                }
            }

            await _context.SaveChangesAsync();

            var replacementTargetIds = replacementIds.Values
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x!)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var existingTargetIds = await _context.Channels
                .Where(x => replacementTargetIds.Contains(x.Id))
                .Select(x => x.Id)
                .ToListAsync();

            var existingTargetSet = existingTargetIds
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var channel in channels)
            {
                var existing = existingDictionary[channel.Id];
                var replacementId = replacementIds[channel.Id];

                existing.ReplacedById =
                    replacementId != null &&
                    existingTargetSet.Contains(replacementId)
                        ? replacementId
                        : null;
            }

            await _context.SaveChangesAsync();
        }
    }
}
