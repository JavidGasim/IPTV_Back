using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Abstracts
{
    public interface ICountrySyncService
    {
        Task<int> SyncCountriesAsync();
    }
}
