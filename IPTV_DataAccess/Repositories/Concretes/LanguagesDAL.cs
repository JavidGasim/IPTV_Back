using IPTV_DataAccess.Data;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Concretes
{
    public class LanguagesDAL : ILanguagesDAL
    {
        private readonly AppDbContext _context;

        public LanguagesDAL(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Languages>> GetAllLanguagesAsync()
        {
            return await _context.Languages
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Languages?> GetLanguageByIdAsync(string id)
        {
            return await _context.Languages
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpsertRangeAsync(List<Languages> languages)
        {
            if (languages == null || languages.Count == 0)
                return;

            // Id-si boş olanları çıxar və təkrarlanan Id-ləri təmizlə
            languages = languages
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .GroupBy(x => x.Id)
                .Select(x => x.First())
                .ToList();

            var incomingIds = languages
                .Select(x => x.Id)
                .ToList();

            // Database-də mövcud olan dilləri Id əsasında tap
            var existingLanguages = await _context.Languages
                .Where(x => incomingIds.Contains(x.Id))
                .ToListAsync();

            var existingDictionary = existingLanguages
                .ToDictionary(x => x.Id);

            foreach (var language in languages)
            {
                if (existingDictionary.TryGetValue(language.Id, out var existing))
                {
                    // Mövcud dili yenilə
                    existing.Name = language.Name;
                    existing.Code = language.Code;
                }
                else
                {
                    // Yeni dili əlavə et
                    _context.Languages.Add(language);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
