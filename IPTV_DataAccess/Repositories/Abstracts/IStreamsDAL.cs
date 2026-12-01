using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Abstracts
{
    public interface IStreamsDAL
    {
        Task<List<Streams>> GetAllStreamsAsync();
        Task<Streams?> GetStreamByIdAsync(string id);
        Task UpsertRangeAsync(List<Streams> streams);
    }
}
