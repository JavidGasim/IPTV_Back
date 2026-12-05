using IPTV_Entities.DTOs;
using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Abstracts
{
    public interface IChannelService
    {
        Task<PagedResult<Channels>> GetAllChannelsAsync(
           int page,
           int pageSize,
           string? search,
           string? country,
           string? category
       );

        Task<Channels?> GetChannelByIdAsync(string id);

        Task<List<Channels>> GetChannelsByCategoryAsync(string category);

        Task<List<Channels>> GetChannelsByCountryAsync(string countryCode);
    }
}
