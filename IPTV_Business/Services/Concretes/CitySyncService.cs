using IPTV_Business.Services.Abstracts;
using IPTV_DataAccess.ExternalApi.Abstracts;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_DataAccess.Repositories.Concretes;
using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Concretes
{
    public class CitySyncService : ICitySyncService
    {
        private readonly IIptvApiClient _iptvApiClient;
        private readonly ICitiesDAL _cityDAL;

        public CitySyncService(
            IIptvApiClient iptvApiClient,
            ICitiesDAL cityDAL)
        {
            _iptvApiClient = iptvApiClient;
            _cityDAL = cityDAL;
        }

        public async Task<int> SyncCitiesAsync()
        {
            var cities = await _iptvApiClient.GetAsync<Cities>("cities.json");

            if (cities.Count == 0)
                return 0;

            foreach (var city in cities)
            {
                city.Id = city.Code;
            }

            cities = cities
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .GroupBy(x => x.Id, StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();

            await _cityDAL.UpsertRangeAsync(cities);

            return cities.Count;
        }
    }
}
