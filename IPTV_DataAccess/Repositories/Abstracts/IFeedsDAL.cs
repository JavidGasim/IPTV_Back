using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Abstracts
{
    public interface IFeedsDAL
    {
        Task<List<Feeds>> GetAllFeedsAsync();
        Task<Feeds?> GetFeedByIdAsync(string channelId, string id);
        Task UpsertRangeAsync(List<Feeds> feeds);
    }
}
