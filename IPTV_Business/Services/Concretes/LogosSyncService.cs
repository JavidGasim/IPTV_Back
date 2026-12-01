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
    public class LogosSyncService : ILogosSyncService
    {
        private readonly IIptvApiClient _iptvApiClient;
        private readonly ILogosDAL _logosDAL;

        public LogosSyncService(
            IIptvApiClient iptvApiClient,
            ILogosDAL logosDAL)
        {
            _iptvApiClient = iptvApiClient;
            _logosDAL = logosDAL;
        }

        public async Task<int> SyncLogosAsync()
        {
            var logos = await _iptvApiClient.GetAsync<Logos>("logos.json");

            if (logos.Count == 0)
                return 0;

            foreach (var logo in logos)
            {
                var uniqueValue = $"{logo.ChannelId}|{logo.FeedId}|{logo.Url}";

                var hash = SHA256.HashData(
                    Encoding.UTF8.GetBytes(uniqueValue));

                logo.Id = Convert.ToHexString(hash);
            }

            logos = logos
                .GroupBy(x => x.Id, StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();

            await _logosDAL.UpsertRangeAsync(logos);

            return logos.Count;
        }
    }
}
