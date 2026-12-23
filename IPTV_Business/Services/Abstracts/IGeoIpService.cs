using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Abstracts
{
    public interface IGeoIpService
    {
        Task<(string? Country, string? City)> GetLocationAsync(
            string? ipAddress);
    }
}
