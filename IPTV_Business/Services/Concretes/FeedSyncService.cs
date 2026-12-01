using IPTV_Business.Services.Abstracts;
using IPTV_DataAccess.ExternalApi.Abstracts;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Concretes
{
    public class FeedSyncService : IFeedSyncService
    {
        private readonly IIptvApiClient _iptvApiClient;
        private readonly IFeedsDAL _feedDAL;

        public FeedSyncService(
            IIptvApiClient iptvApiClient,
            IFeedsDAL feedDAL)
        {
            _iptvApiClient = iptvApiClient;
            _feedDAL = feedDAL;
        }

        public async Task<int> SyncFeedsAsync()
        {
            var feeds = await _iptvApiClient
                .GetAsync<Feeds>("feeds.json");

            if (feeds.Count == 0)
                return 0;

            feeds = feeds
                .Where(x =>
                    !string.IsNullOrWhiteSpace(x.ChannelId) &&
                    !string.IsNullOrWhiteSpace(x.Id))
                .GroupBy(x => new { x.ChannelId, x.Id })
                .Select(x => x.First())
                .ToList();

            await _feedDAL.UpsertRangeAsync(feeds);

            return feeds.Count;
        }
    }
}
