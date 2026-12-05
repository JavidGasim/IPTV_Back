using IPTV_Business.Services.Abstracts;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Concretes
{
    public class StreamsManager : IStreamsService
    {
        private readonly IStreamsDAL _streamsDAL;

        public StreamsManager(IStreamsDAL streamsDAL)
        {
            _streamsDAL = streamsDAL;
        }

        public async Task<List<Streams>> GetAllStreamsAsync()
        {
            return await _streamsDAL.GetAllStreamsAsync();
        }

        public async Task<Streams?> GetStreamByIdAsync(string id)
        {
            return await _streamsDAL.GetStreamByIdAsync(id);
        }

        public async Task<List<Streams>> GetStreamsByChannelAsync(string channelId)
        {
            return await _streamsDAL.GetStreamsByChannelAsync(channelId);
        }

        public async Task<List<Streams>> GetStreamsByCategoryAsync(string categoryId)
        {
            return await _streamsDAL.GetStreamsByCategoryAsync(categoryId);
        }

        public async Task<List<Streams>> GetStreamsByCountryAsync(string countryCode)
        {
            return await _streamsDAL.GetStreamsByCountryAsync(countryCode);
        }

        public async Task<List<Streams>> GetStreamsByRegionAsync(string regionCode)
        {
            return await _streamsDAL.GetStreamsByRegionAsync(regionCode);
        }

        public async Task<List<Streams>> GetBlocklistedStreamsAsync()
        {
            return await _streamsDAL.GetBlocklistedStreamsAsync();
        }
    }
}
