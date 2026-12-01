using IPTV_Business.Services.Abstracts;
using IPTV_DataAccess.ExternalApi.Abstracts;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Concretes
{
    public class TimezonesSyncService : ITimezonesSyncService
    {
        private readonly IIptvApiClient _iptvApiClient;
        private readonly ITimezonesDAL _timezonesDAL;

        public TimezonesSyncService(
            IIptvApiClient iptvApiClient,
            ITimezonesDAL timezonesDAL)
        {
            _iptvApiClient = iptvApiClient;
            _timezonesDAL = timezonesDAL;
        }

        public async Task<int> SyncTimezonesAsync()
        {
            var timezones = await _iptvApiClient
                .GetAsync<Timezones>("timezones.json");

            if (timezones.Count == 0)
                return 0;

            timezones = timezones
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .GroupBy(x => x.Id, StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();

            await _timezonesDAL.UpsertRangeAsync(timezones);

            return timezones.Count;
        }
    }
}
