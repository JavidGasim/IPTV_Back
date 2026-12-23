using IPTV_Business.Services.Abstracts;
using Microsoft.Extensions.Caching.Memory;

namespace IPTV_API.Middlewares
{
    public class ActivityLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ActivityLoggingMiddleware> _logger;

        public ActivityLoggingMiddleware(
            RequestDelegate next,
            ILogger<ActivityLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, IActivityLogService activityLogService, IGeoIpService geoIpService, IMemoryCache memoryCache)
        {
            _logger.LogInformation("ActivityLoggingMiddleware executed: {Path}", context.Request.Path);

            await _next(context);

            var path = context.Request.Path.Value?.ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(path) ||
                !path.StartsWith("/api/"))
            {
                return;
            }

            // Hələlik yalnız uğurlu sorğuları qeydə alırıq.
            if (context.Response.StatusCode < 200 ||
                context.Response.StatusCode >= 400)
            {
                return;
            }

            var platform = context.Request.Headers["X-Client-Platform"]
                .FirstOrDefault();

            // Platformanı hələlik yalnız tanınan dəyərlərdən qəbul edirik.
            platform = platform?.ToLowerInvariant() switch
            {
                "web" => "Web",
                "tizen" => "Tizen",
                _ => "Unknown"
            };

            var userAgent = context.Request.Headers.UserAgent.ToString();

            try
            {
                var ipAddress = context.Connection.RemoteIpAddress?.ToString();

                string? country = null;
                string? city = null;

                if (!string.IsNullOrWhiteSpace(ipAddress))
                {
                    var cacheKey = $"GeoIP:{ipAddress}";

                    if (memoryCache.TryGetValue(
                        cacheKey,
                        out (string? Country, string? City) cachedLocation))
                    {
                        country = cachedLocation.Country;
                        city = cachedLocation.City;
                    }
                    else
                    {
                        var location = await geoIpService.GetLocationAsync(ipAddress);

                        country = location.Country;
                        city = location.City;

                        if (!string.IsNullOrWhiteSpace(country) ||
                            !string.IsNullOrWhiteSpace(city))
                        {
                            memoryCache.Set(
                                cacheKey,
                                location,
                                TimeSpan.FromHours(24));
                        }
                    }
                }

                await activityLogService.LogAsync(
                    ipAddress,
                    country,
                    city,
                    platform,
                    "ApiRequest",
                    userAgent
                );

                _logger.LogInformation("Activity log saved successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save activity log.");
            }
        }
    }
}
