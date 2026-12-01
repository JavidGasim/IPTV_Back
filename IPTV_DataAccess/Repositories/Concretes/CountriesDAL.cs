using IPTV_DataAccess.Data;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Concretes
{
    public class CountriesDAL : ICountriesDAL
    {
        private readonly AppDbContext _context;

        public CountriesDAL(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Countries>> GetAllCountriesAsync()
        {
            return await _context.Countries
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Countries?> GetCountryByIdAsync(string id)
        {
            return await _context.Countries
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpsertRangeAsync(List<Countries> countries)
        {
            if (countries == null || countries.Count == 0)
                return;

            var incomingNames = countries
                .Select(x => x.Name)
                .Distinct()
                .ToList();

            var existingCountries = await _context.Countries
                .Where(x => incomingNames.Contains(x.Name))
                .ToListAsync();

            var existingCountriesDictionary = existingCountries
                .ToDictionary(
                    x => x.Name,
                    StringComparer.OrdinalIgnoreCase
                );

            foreach (var country in countries)
            {
                if (existingCountriesDictionary.TryGetValue(
                    country.Name, out var existing))
                {
                    existing.Code = country.Code;
                    existing.LanguageCodes = country.LanguageCodes;
                    existing.Flag = country.Flag;
                }
                else
                {
                    _context.Countries.Add(country);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
