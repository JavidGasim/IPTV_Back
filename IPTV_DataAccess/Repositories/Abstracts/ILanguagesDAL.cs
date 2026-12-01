using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Abstracts
{
    public interface ILanguagesDAL
    {
        Task<List<Languages>> GetAllLanguagesAsync();

        Task<Languages?> GetLanguageByIdAsync(string id);

        Task UpsertRangeAsync(List<Languages> languages);
    }
}
