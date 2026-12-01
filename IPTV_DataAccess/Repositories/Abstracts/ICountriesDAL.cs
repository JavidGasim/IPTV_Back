using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Abstracts
{
    public interface ICountriesDAL
    {
        Task<List<Countries>> GetAllCountriesAsync();

        Task<Countries?> GetCountryByIdAsync(string id);

        Task UpsertRangeAsync(List<Countries> countries);
    }
}
