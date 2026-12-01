using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Abstracts
{
    public interface ITimezonesDAL
    {
        Task<List<Timezones>> GetAllTimezonesAsync();
        Task<Timezones?> GetTimezoneByIdAsync(string id);
        Task UpsertRangeAsync(List<Timezones> timezones);
    }
}
