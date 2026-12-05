using IPTV_Business.Services.Abstracts;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Concretes
{
    public class CountriesService : ICountriesService
    {
        private readonly ICountriesDAL _countriesDAL;
        public CountriesService(ICountriesDAL countriesDAL)
        {
            _countriesDAL = countriesDAL;
        }
        public async Task<List<Countries>> GetAllCountriesAsync()
        {
            return await _countriesDAL.GetAllCountriesAsync();
        }
        public async Task<Countries?> GetCountryByIdAsync(string id)
        {
            return await _countriesDAL.GetCountryByIdAsync(id);
        }
    }
}
