using IPTV_Business.Services.Abstracts;
using IPTV_DataAccess.ExternalApi.Abstracts;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Concretes
{
    public class BlocklistSyncService : IBlocklistSyncService
    {
        private readonly IIptvApiClient _iptvApiClient;
        private readonly IBlocklistDAL _blocklistDAL;

        public BlocklistSyncService(
            IIptvApiClient iptvApiClient,
            IBlocklistDAL blocklistDAL)
        {
            _iptvApiClient = iptvApiClient;
            _blocklistDAL = blocklistDAL;
        }

        public async Task<int> SyncBlocklistAsync()
        {
            var blocklist = await _iptvApiClient.GetAsync<Blocklist>("blocklist.json");

            if (blocklist.Count == 0)
                return 0;

            foreach (var item in blocklist)
            {
                var uniqueValue = $"{item.ChannelId}|{item.Reason}|{item.Ref}";

                var hashBytes = System.Security.Cryptography.SHA256.HashData(
                    System.Text.Encoding.UTF8.GetBytes(uniqueValue)
                );

                item.Id = Convert.ToHexString(hashBytes);
            }

            blocklist = blocklist
                .GroupBy(x => x.Id, StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();

            await _blocklistDAL.UpsertRangeAsync(blocklist);

            return blocklist.Count;
        }
    }
}
