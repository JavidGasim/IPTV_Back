using IPTV_DataAccess.Data;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Concretes
{
    public class SubdivisionsDAL : ISubdivisionsDAL
    {
        private readonly AppDbContext _context;

        public SubdivisionsDAL(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Subdivisions>> GetAllSubdivisionsAsync()
        {
            return await _context.Subdivisions
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Subdivisions?> GetSubdivisionByIdAsync(string id)
        {
            return await _context.Subdivisions
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpsertRangeAsync(List<Subdivisions> subdivisions)
        {
            if (subdivisions == null || subdivisions.Count == 0)
                return;

            subdivisions = subdivisions
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .GroupBy(x => x.Id, StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .ToList();

            var incomingIds = subdivisions.Select(x => x.Id).ToList();

            var countryCodes = subdivisions
                .Where(x => !string.IsNullOrWhiteSpace(x.CountryCode))
                .Select(x => x.CountryCode)
                .Distinct()
                .ToList();

            var existingCountryCodes = await _context.Countries
                .Where(x => countryCodes.Contains(x.Code))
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

            var existingSubdivisions = await _context.Subdivisions
                .Where(x => incomingIds.Contains(x.Id))
                .ToListAsync();

            var existingDictionary = existingSubdivisions
                .ToDictionary(x => x.Id, StringComparer.OrdinalIgnoreCase);

            // Əvvəlcə əsas məlumatları əlavə et və yenilə.
            foreach (var item in subdivisions)
            {
                if (existingDictionary.TryGetValue(item.Id, out var existing))
                {
                    existing.CountryCode = item.CountryCode;
                    existing.Name = item.Name;
                    existing.Code = item.Code;
                }
                else
                {
                    // ParentCode ikinci mərhələdə təyin ediləcək.
                    item.ParentCode = null;
                    _context.Subdivisions.Add(item);
                }
            }

            await _context.SaveChangesAsync();

            // Parent əlaqələrini əsas qeydlər yaradıldıqdan sonra təyin et.
            var parentCodes = subdivisions
                .Where(x => !string.IsNullOrWhiteSpace(x.ParentCode))
                .Select(x => x.ParentCode!)
                .Distinct()
                .ToList();

            var existingParentCodes = await _context.Subdivisions
                .Where(x => parentCodes.Contains(x.Code))
                .Select(x => x.Code)
                .ToHashSetAsync();

            var missingParentCodes = parentCodes
                .Where(x => !existingParentCodes.Contains(x))
                .ToList();

            if (missingParentCodes.Count > 0)
            {
                throw new InvalidOperationException(
                    $"Missing Parent Codes: {string.Join(", ", missingParentCodes.Take(20))}");
            }

            foreach (var item in subdivisions)
            {
                var existing = await _context.Subdivisions
                    .FirstOrDefaultAsync(x => x.Id == item.Id);

                if (existing != null)
                    existing.ParentCode = item.ParentCode;
            }

            await _context.SaveChangesAsync();
        }
    }
}
