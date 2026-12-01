using IPTV_Business.Services.Abstracts;
using IPTV_DataAccess.ExternalApi.Abstracts;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Concretes
{
    public class RegionsSyncService : IRegionsSyncService
    {
        private readonly IIptvApiClient _iptvApiClient;
        private readonly IRegionsDAL _regionsDAL;

        public RegionsSyncService(
            IIptvApiClient iptvApiClient,
            IRegionsDAL regionsDAL)
        {
            _iptvApiClient = iptvApiClient;
            _regionsDAL = regionsDAL;
        }

        public async Task<int> SyncRegionsAsync()
        {
            var regions = await _iptvApiClient
                .GetAsync<Regions>("regions.json");

            if (regions.Count == 0)
                return 0;

            foreach (var region in regions)
            {
                region.Id = region.Code;
            }

            regions = regions
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .GroupBy(x => x.Id, StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();

            await _regionsDAL.UpsertRangeAsync(regions);

            return regions.Count;
        }
    }
}
