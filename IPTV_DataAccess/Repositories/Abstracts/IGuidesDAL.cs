using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Abstracts
{
    public interface IGuidesDAL
    {
        Task<List<Guides>> GetAllGuidesAsync();
        Task<Guides?> GetGuideByIdAsync(string id);
        Task UpsertRangeAsync(List<Guides> guides);
    }
}
