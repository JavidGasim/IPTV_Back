using IPTV_Business.Services.Abstracts;
using IPTV_DataAccess.ExternalApi.Abstracts;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Concretes
{
    public class SubdivisionsSyncService : ISubdivisionsSyncService
    {
        private readonly IIptvApiClient _iptvApiClient;
        private readonly ISubdivisionsDAL _subdivisionsDAL;

        public SubdivisionsSyncService(
            IIptvApiClient iptvApiClient,
            ISubdivisionsDAL subdivisionsDAL)
        {
            _iptvApiClient = iptvApiClient;
            _subdivisionsDAL = subdivisionsDAL;
        }

        public async Task<int> SyncSubdivisionsAsync()
        {
            var subdivisions = await _iptvApiClient
                .GetAsync<Subdivisions>("subdivisions.json");

            if (subdivisions.Count == 0)
                return 0;

            foreach (var subdivision in subdivisions)
            {
                subdivision.Id = subdivision.Code;
            }

            subdivisions = subdivisions
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .GroupBy(x => x.Id, StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();

            await _subdivisionsDAL.UpsertRangeAsync(subdivisions);

            return subdivisions.Count;
        }
    }
}
