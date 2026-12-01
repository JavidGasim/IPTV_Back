using IPTV_DataAccess.ExternalApi.Abstracts;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace IPTV_DataAccess.ExternalApi.Concretes
{
    public class IptvApiClient : IIptvApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public IptvApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public async Task<List<T>> GetAsync<T>(string endpoint, CancellationToken cancellationToken = default)
        {
            var result = await _httpClient.GetFromJsonAsync<List<T>>(endpoint, _jsonOptions, cancellationToken);

            return result ?? new List<T>();
        }
    }
}
