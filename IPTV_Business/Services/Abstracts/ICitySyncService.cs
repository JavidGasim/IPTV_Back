using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Abstracts
{
    public interface ICitySyncService
    {
        Task<int> SyncCitiesAsync();
    }
}
