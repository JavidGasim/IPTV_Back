using IPTV_Business.Services.Abstracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IPTV_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TimezonesController : ControllerBase
    {
        private readonly ITimezonesSyncService _timezonesSyncService;

        public TimezonesController(ITimezonesSyncService timezonesSyncService)
        {
            _timezonesSyncService = timezonesSyncService;
        }

        [HttpPost("synchronize")]
        public async Task<IActionResult> Synchronize()
        {
            try
            {
                var total = await _timezonesSyncService.SyncTimezonesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Timezones synchronized successfully.",
                    total
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Timezones synchronization failed.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }
    }
}
