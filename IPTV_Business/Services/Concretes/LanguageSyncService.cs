using IPTV_Business.Services.Abstracts;
using IPTV_DataAccess.ExternalApi.Abstracts;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Concretes
{
    public class LanguageSyncService : ILanguageSyncService
    {
        private readonly IIptvApiClient _iptvApiClient;
        private readonly ILanguagesDAL _languageDAL;

        public LanguageSyncService(
            IIptvApiClient iptvApiClient,
            ILanguagesDAL languageDAL)
        {
            _iptvApiClient = iptvApiClient;
            _languageDAL = languageDAL;
        }

        public async Task<int> SyncLanguagesAsync()
        {
            var languages = await _iptvApiClient.GetAsync<Languages>("languages.json");

            if (languages.Count == 0)
                return 0;

            foreach (var language in languages)
            {
                language.Id = language.Code;
            }

            languages = languages
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .GroupBy(x => x.Id, StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();

            await _languageDAL.UpsertRangeAsync(languages);

            return languages.Count;
        }
    }
}
