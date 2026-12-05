using IPTV_Business.Services.Abstracts;
using IPTV_DataAccess.Repositories.Abstracts;
using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Concretes
{
    public class LogoService : ILogoService
    {
        private readonly ILogosDAL _logosDAL;
        public LogoService(ILogosDAL logosDAL)
        {
            _logosDAL = logosDAL;
        }
        public async Task<List<Logos>> GetAllLogosAsync()
        {
            return await _logosDAL.GetAllLogosAsync();
        }
        public async Task<Logos?> GetLogoByIdAsync(string id)
        {
            return await _logosDAL.GetLogoByIdAsync(id);
        }
    }
}
