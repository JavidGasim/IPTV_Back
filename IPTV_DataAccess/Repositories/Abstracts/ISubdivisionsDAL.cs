using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.Repositories.Abstracts
{
    public interface ISubdivisionsDAL
    {
        Task<List<Subdivisions>> GetAllSubdivisionsAsync();
        Task<Subdivisions?> GetSubdivisionByIdAsync(string id);
        Task UpsertRangeAsync(List<Subdivisions> subdivisions);
    }
}
