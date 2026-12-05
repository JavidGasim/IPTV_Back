using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Abstracts
{
    public interface ICategoryService
    {
        Task<List<Categories>> GetAllCategoriesAsync();
        Task<Categories?> GetCategoryByIdAsync(string id);
    }
}
