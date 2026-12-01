using IPTV_Business.Services.Abstracts;
using IPTV_DataAccess.ExternalApi.Abstracts;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace IPTV_Business.Services.Concretes
{
    public class StreamsSyncService : IStreamsSyncService
    {
        private readonly IIptvApiClient _iptvApiClient;
        private readonly IStreamsDAL _streamsDAL;

        public StreamsSyncService(
            IIptvApiClient iptvApiClient,
            IStreamsDAL streamsDAL)
        {
            _iptvApiClient = iptvApiClient;
            _streamsDAL = streamsDAL;
        }

        public async Task<int> SyncStreamsAsync()
        {
            var streams = await _iptvApiClient.GetAsync<Streams>("streams.json");

            if (streams.Count == 0)
                return 0;

            foreach (var stream in streams)
            {
                var uniqueValue =
                    $"{stream.ChannelId}|{stream.FeedId}|{stream.Title}|{stream.Url}";

                var hash = SHA256.HashData(
                    Encoding.UTF8.GetBytes(uniqueValue));

                stream.Id = Convert.ToHexString(hash);
            }

            streams = streams
                .GroupBy(x => x.Id, StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();

            await _streamsDAL.UpsertRangeAsync(streams);

            return streams.Count;
        }
    }
}
