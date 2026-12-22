using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Abstracts
{
    public interface IEmailService
    {
        Task SendAsync(string to, string subject, string body);
    }
}
