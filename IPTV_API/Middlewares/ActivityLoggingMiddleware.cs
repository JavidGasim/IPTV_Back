using IPTV_Business.Services.Abstracts;

namespace IPTV_API.Middlewares
{
    public class ActivityLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        public ActivityLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(
            HttpContext context,
            IActivityLogService activityLogService)
        {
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

            await activityLogService.LogAsync(
                context.Connection.RemoteIpAddress?.ToString(),
                null,
                null,
                platform,
                "ApiRequest",
                userAgent
            );
        }
    }
}
