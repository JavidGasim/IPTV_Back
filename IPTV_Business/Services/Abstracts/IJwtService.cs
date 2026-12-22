using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Abstracts
{
    public interface IJwtService
    {
        string GenerateToken(string email, string role);
    }
}
