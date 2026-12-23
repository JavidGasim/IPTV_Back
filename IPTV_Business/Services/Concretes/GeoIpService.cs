using IPTV_Business.Services.Abstracts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace IPTV_Business.Services.Concretes
{
    public class GeoIpService : IGeoIpService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<GeoIpService> _logger;

        public GeoIpService(
            HttpClient httpClient,
            IConfiguration configuration,
            ILogger<GeoIpService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<(string? Country, string? City)> GetLocationAsync(
            string? ipAddress)
        {
            if (!IPAddress.TryParse(ipAddress, out var ip))
                return (null, null);

            if (IPAddress.IsLoopback(ip) ||
                ip.IsIPv4MappedToIPv6 && IPAddress.IsLoopback(ip.MapToIPv4()) ||
                IsPrivateIp(ip))
            {
                return (null, null);
            }

            var apiKey = _configuration["GeoIp:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                _logger.LogWarning("GeoIP API key is not configured.");
                return (null, null);
            }

            try
            {
                using var request = new HttpRequestMessage(
                    HttpMethod.Get,
                    $"https://api.ipwho.org/ip/{ip}");

                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", apiKey);

                using var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning(
                        "GeoIP request failed with status code {StatusCode}.",
                        response.StatusCode);

                    return (null, null);
                }

                await using var stream =
                    await response.Content.ReadAsStreamAsync();

                using var document = await JsonDocument.ParseAsync(stream);

                var root = document.RootElement;

                if (root.TryGetProperty("data", out var data))
                {
                    string? country = null;
                    string? city = null;
                    if (data.TryGetProperty("geoLocation", out var location))
                    {
                        if (location.TryGetProperty("country", out var countryElement))
                            country = countryElement.GetString();

                        if (location.TryGetProperty("city", out var cityElement))
                            city = cityElement.GetString();
                    }

                    return (country, city);
                }

                return (null, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GeoIP lookup failed.");
                return (null, null);
            }
        }

        private static bool IsPrivateIp(IPAddress ip)
        {
            if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6)
                return ip.IsIPv6LinkLocal ||
                       ip.IsIPv6SiteLocal ||
                       ip.IsIPv6UniqueLocal;

            var bytes = ip.GetAddressBytes();

            return bytes[0] == 10 ||
                   bytes[0] == 127 ||
                   bytes[0] == 169 && bytes[1] == 254 ||
                   bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31 ||
                   bytes[0] == 192 && bytes[1] == 168;
        }
    }
}
