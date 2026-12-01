using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Abstracts
{
    public interface IBlocklistDAL
    {
        Task<List<Blocklist>> GetAllBlocklistAsync();
        Task<Blocklist?> GetBlocklistByIdAsync(string id);
        Task UpsertRangeAsync(List<Blocklist> blocklist);
    }
}
