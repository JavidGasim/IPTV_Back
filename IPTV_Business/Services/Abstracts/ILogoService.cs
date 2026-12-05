using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Abstracts
{
    public interface ILogoService
    {
        Task<List<Logos>> GetAllLogosAsync();
        Task<Logos?> GetLogoByIdAsync(string id);
    }
}
