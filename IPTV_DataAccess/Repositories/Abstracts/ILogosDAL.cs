using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Abstracts
{
    public interface ILogosDAL
    {
        Task<List<Logos>> GetAllLogosAsync();

        Task<Logos?> GetLogoByIdAsync(string id);

        Task UpsertRangeAsync(List<Logos> logos);
    }
}
