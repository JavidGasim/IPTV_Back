using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Abstracts
{
    public interface IStreamsService
    {
        Task<List<Streams>> GetAllStreamsAsync();

        Task<Streams?> GetStreamByIdAsync(string id);

        Task<List<Streams>> GetStreamsByChannelAsync(string channelId);

        Task<List<Streams>> GetStreamsByCategoryAsync(string categoryId);

        Task<List<Streams>> GetStreamsByCountryAsync(string countryCode);

        Task<List<Streams>> GetStreamsByRegionAsync(string regionCode);

        Task<List<Streams>> GetBlocklistedStreamsAsync();
    }
}
