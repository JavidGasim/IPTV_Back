using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Abstracts
{
    public interface IRegionsDAL
    {
        Task<List<Regions>> GetAllRegionsAsync();
        Task<Regions?> GetRegionByIdAsync(string id);
        Task UpsertRangeAsync(List<Regions> regions);
    }
}
