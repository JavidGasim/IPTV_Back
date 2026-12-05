using IPTV_Business.Services.Abstracts;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.DTOs;
using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Concretes
{
    public class ChannelService : IChannelService
    {
        private readonly IChannelDAL _channelDAL;

        public ChannelService(IChannelDAL channelDAL)
        {
            _channelDAL = channelDAL;
        }

        public async Task<PagedResult<Channels>> GetAllChannelsAsync(
            int page,
            int pageSize,
            string? search,
            string? country,
            string? category)
        {
            return await _channelDAL.GetAllChannelsAsync(
                page,
                pageSize,
                search,
                country,
                category
            );
        }

        public async Task<Channels?> GetChannelByIdAsync(string id)
        {
            return await _channelDAL.GetChannelByIdAsync(id);
        }

        public async Task<List<Channels>> GetChannelsByCategoryAsync(string category)
        {
            return await _channelDAL.GetChannelsByCategoryAsync(category);
        }

        public async Task<List<Channels>> GetChannelsByCountryAsync(string countryCode)
        {
            return await _channelDAL.GetChannelsByCountryAsync(countryCode);
        }
    }
}
