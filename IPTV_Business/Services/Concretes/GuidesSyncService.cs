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
    public class GuidesSyncService : IGuidesSyncService
    {
        private readonly IIptvApiClient _iptvApiClient;
        private readonly IGuidesDAL _guidesDAL;

        public GuidesSyncService(
            IIptvApiClient iptvApiClient,
            IGuidesDAL guidesDAL)
        {
            _iptvApiClient = iptvApiClient;
            _guidesDAL = guidesDAL;
        }

        public async Task<int> SyncGuidesAsync()
        {
            var guides = await _iptvApiClient.GetAsync<Guides>("guides.json");

            if (guides.Count == 0)
                return 0;

            foreach (var guide in guides)
            {
                var uniqueValue =
                    $"{guide.ChannelId}|{guide.FeedId}|{guide.Site}|{guide.SiteId}|{guide.Lang}";

                var hash = SHA256.HashData(
                    Encoding.UTF8.GetBytes(uniqueValue));

                guide.Id = Convert.ToHexString(hash);
            }

            guides = guides
                .GroupBy(x => x.Id, StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();

            await _guidesDAL.UpsertRangeAsync(guides);

            return guides.Count;
        }
    }
}
