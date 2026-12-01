using IPTV_Business.Services.Abstracts;
using IPTV_DataAccess.ExternalApi.Abstracts;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Concretes
{
    public class ChannelSyncService : IChannelSyncService
    {
        private readonly IIptvApiClient _iptvApiClient;
        private readonly IChannelDAL _channelDAL;   

        public ChannelSyncService(IIptvApiClient iptvApiClient, IChannelDAL channelDAL)
        {
            _iptvApiClient = iptvApiClient;
            _channelDAL = channelDAL;
        }

        public async Task<int> SyncChannelsAsync()
        {
            var channels = await _iptvApiClient.GetAsync<Channels>("channels.json");

            if (channels.Count == 0)
                return 0;

            channels = channels.GroupBy(x => x.Id).Select(x => x.First()).ToList();

            await _channelDAL.UpsertRangeAsync(channels);

            return channels.Count;
        }
    }
}
