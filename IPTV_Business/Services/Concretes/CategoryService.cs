using IPTV_Business.Services.Abstracts;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_DataAccess.Repositories.Concretes;
using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Concretes
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoriesDAL _categoryDAL;

        public CategoryService(ICategoriesDAL categoryDAL)
        {
            _categoryDAL = categoryDAL;
        }

        public async Task<List<Categories>> GetAllCategoriesAsync()
        {
            return await _categoryDAL.GetAllCategoriesAsync();
        }

        public async Task<Categories?> GetCategoryByIdAsync(string id)
        {
            return await _categoryDAL.GetCategoryByIdAsync(id);
        }
    }
}

