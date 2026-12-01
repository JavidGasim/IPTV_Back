using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Abstracts
{
    public interface ICitiesDAL
    {
        Task<List<Cities>> GetAllCitiesAsync();
        Task<Cities?> GetCityByIdAsync(string id);
        Task UpsertRangeAsync(List<Cities> cities);
    }
}
