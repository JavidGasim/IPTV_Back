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
    public class CategorySyncService : ICategorySyncService
    {
        private readonly IIptvApiClient _iptvApiClient;
        private readonly ICategoriesDAL _categoryDAL;

        public CategorySyncService(
            IIptvApiClient iptvApiClient,
            ICategoriesDAL categoryDAL)
        {
            _iptvApiClient = iptvApiClient;
            _categoryDAL = categoryDAL;
        }

        public async Task<int> SyncCategoriesAsync()
        {
            var categories = await _iptvApiClient
                .GetAsync<Categories>("categories.json");

            if (categories.Count == 0)
                return 0;

            categories = categories
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .GroupBy(x => x.Id)
                .Select(x => x.First())
                .ToList();

            await _categoryDAL.UpsertRangeAsync(categories);

            return categories.Count;
        }
    }
}
