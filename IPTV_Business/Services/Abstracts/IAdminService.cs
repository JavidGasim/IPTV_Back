using IPTV_Entities.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_Business.Services.Abstracts
{
    public interface IAdminService
    {
        Task RegisterAsync(string email, string password);

        Task<bool> ApproveRegistrationAsync(
            string email,
            string approvalCode);

        Task RejectRegistrationAsync(string email);

        Task<string?> LoginAsync(string email, string password);
        Task EnsureOwnerExistsAsync();
        Task<List<AdminRegistrationRequest>> GetPendingRequestsAsync();
    }
}
