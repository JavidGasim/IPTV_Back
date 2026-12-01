using IPTV_DataAccess.Data;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Concretes
{
    public class CityDAL : ICitiesDAL
    {
        private readonly AppDbContext _context;

        public CityDAL(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Cities>> GetAllCitiesAsync()
        {
            return await _context.Cities
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Cities?> GetCityByIdAsync(string id)
        {
            return await _context.Cities
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpsertRangeAsync(List<Cities> cities)
        {
            if (cities == null || cities.Count == 0)
                return;

            cities = cities
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .GroupBy(x => x.Id, StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();

            var incomingIds = cities.Select(x => x.Id).ToList();

            var countryCodes = cities
                .Where(x => !string.IsNullOrWhiteSpace(x.CountryCode))
                .Select(x => x.CountryCode)
                .Distinct()
                .ToList();

            var subdivisionCodes = cities
                .Where(x => !string.IsNullOrWhiteSpace(x.SubdivisionCode))
                .Select(x => x.SubdivisionCode!)
                .Distinct()
                .ToList();

            var existingCountryCodes = await _context.Countries
                .Where(x => countryCodes.Contains(x.Code))
                .Select(x => x.Code)
                .ToHashSetAsync();

            var existingSubdivisionCodes = await _context.Subdivisions
                .Where(x => subdivisionCodes.Contains(x.Code))
                .Select(x => x.Code)
                .ToHashSetAsync();

            var missingCountryCodes = countryCodes
                .Where(x => !existingCountryCodes.Contains(x))
                .ToList();

            if (missingCountryCodes.Count > 0)
            {
                throw new InvalidOperationException(
                    $"Missing Country Codes: {string.Join(", ", missingCountryCodes.Take(20))}");
            }

            var missingSubdivisionCodes = subdivisionCodes
                .Where(x => !existingSubdivisionCodes.Contains(x))
                .ToList();

            if (missingSubdivisionCodes.Count > 0)
            {
                throw new InvalidOperationException(
                    $"Missing Subdivision Codes: {string.Join(", ", missingSubdivisionCodes.Take(20))}");
            }

            var existingCities = await _context.Cities
                .Where(x => incomingIds.Contains(x.Id))
                .ToListAsync();

            var existingDictionary = existingCities
                .ToDictionary(x => x.Id, StringComparer.OrdinalIgnoreCase);

            foreach (var item in cities)
            {
                if (existingDictionary.TryGetValue(item.Id, out var existing))
                {
                    existing.CountryCode = item.CountryCode;
                    existing.SubdivisionCode = item.SubdivisionCode;
                    existing.Name = item.Name;
                    existing.Code = item.Code;
                    existing.WikidataId = item.WikidataId;
                }
                else
                {
                    _context.Cities.Add(item);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
