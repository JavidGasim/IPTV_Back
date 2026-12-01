using IPTV_Business.Services.Abstracts;
using IPTV_DataAccess.ExternalApi.Abstracts;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Concretes
{
    public class CountrySyncService : ICountrySyncService
    {
        private readonly IIptvApiClient _iptvApiClient;
        private readonly ICountriesDAL _countryDAL;

        public CountrySyncService(
            IIptvApiClient iptvApiClient,
            ICountriesDAL countryDAL)
        {
            _iptvApiClient = iptvApiClient;
            _countryDAL = countryDAL;
        }

        public async Task<int> SyncCountriesAsync()
        {
            var countries = await _iptvApiClient
                .GetAsync<Countries>("countries.json");

            if (countries.Count == 0)
                return 0;

            // API-də Id yoxdur, Code əsasında Id təyin edirik.
            foreach (var country in countries)
            {
                country.Id = country.Code;
            }

            // Təkrar yoxlaması Name əsasında aparılır.
            countries = countries
                .GroupBy(x => x.Name.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();

            await _countryDAL.UpsertRangeAsync(countries);

            return countries.Count;
        }
    }
}
