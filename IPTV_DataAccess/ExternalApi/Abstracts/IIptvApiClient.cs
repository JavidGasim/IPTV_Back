using System;
using System.Collections.Generic;
using System.Text;

namespace IPTV_DataAccess.ExternalApi.Abstracts
{
    public interface IIptvApiClient
    {
        Task<List<T>> GetAsync<T>(
            string endpoint,
            CancellationToken cancellationToken = default
        );
    }
}
