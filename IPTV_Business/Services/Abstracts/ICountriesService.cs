using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Abstracts
{
    public interface ICountriesService
    {
        Task<List<Countries>> GetAllCountriesAsync();

        Task<Countries?> GetCountryByIdAsync(string id);
    }
}
