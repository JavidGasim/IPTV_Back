using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Abstracts
{
    public interface ICategoriesDAL
    {
        Task<List<Categories>> GetAllCategoriesAsync();
        Task<Categories?> GetCategoryByIdAsync(string id);
        Task UpsertRangeAsync(List<Categories> categories);
    }
}
