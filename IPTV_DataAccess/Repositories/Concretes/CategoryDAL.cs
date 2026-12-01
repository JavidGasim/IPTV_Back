using IPTV_DataAccess.Data;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Concretes
{
    public class CategoryDAL : ICategoriesDAL
    {
        private readonly AppDbContext _context;

        public CategoryDAL(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Categories>> GetAllCategoriesAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Categories?> GetCategoryByIdAsync(string id)
        {
            return await _context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpsertRangeAsync(List<Categories> categories)
        {
            if (categories == null || categories.Count == 0)
                return;

            categories = categories
                .Where(x => !string.IsNullOrWhiteSpace(x.Id))
                .GroupBy(x => x.Id)
                .Select(x => x.First())
                .ToList();

            var incomingIds = categories
                .Select(x => x.Id)
                .ToList();

            var existingCategories = await _context.Categories
                .Where(x => incomingIds.Contains(x.Id))
                .ToListAsync();

            var existingDictionary = existingCategories
                .ToDictionary(x => x.Id);

            foreach (var category in categories)
            {
                if (existingDictionary.TryGetValue(category.Id, out var existing))
                {
                    existing.Name = category.Name;
                    existing.Description = category.Description;
                }
                else
                {
                    _context.Categories.Add(category);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
