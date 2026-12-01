using IPTV_Business.Services.Abstracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IPTV_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuidesController : ControllerBase
    {
        private readonly IGuidesSyncService _guidesSyncService;

        public GuidesController(IGuidesSyncService guidesSyncService)
        {
            _guidesSyncService = guidesSyncService;
        }

        [HttpPost("synchronize")]
        public async Task<IActionResult> Synchronize()
        {
            try
            {
                var total = await _guidesSyncService.SyncGuidesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Guides synchronized successfully.",
                    total
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Guides synchronization failed.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }
    }
}
