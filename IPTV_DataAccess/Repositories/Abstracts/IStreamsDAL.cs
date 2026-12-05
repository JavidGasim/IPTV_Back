using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Abstracts
{
    public interface IStreamsDAL
    {
        Task<List<Streams>> GetAllStreamsAsync();

        Task<Streams?> GetStreamByIdAsync(string id);

        Task<List<Streams>> GetStreamsByChannelAsync(string channelId);

        Task<List<Streams>> GetStreamsByCategoryAsync(string categoryId);

        Task<List<Streams>> GetStreamsByCountryAsync(string countryCode);

        Task<List<Streams>> GetStreamsByRegionAsync(string regionCode);

        Task<List<Streams>> GetBlocklistedStreamsAsync();

        Task UpsertRangeAsync(List<Streams> streams);
    }
}
