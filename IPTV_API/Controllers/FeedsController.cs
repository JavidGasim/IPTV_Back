using IPTV_Business.Services.Abstracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IPTV_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeedsController : ControllerBase
    {
        private readonly IFeedSyncService _feedSyncService;

        public FeedsController(IFeedSyncService feedSyncService)
        {
            _feedSyncService = feedSyncService;
        }

        [HttpPost("synchronize")]
        public async Task<IActionResult> SynchronizeFeeds()
        {
            try
            {
                var count = await _feedSyncService.SyncFeedsAsync();

                return Ok(new
                {
                    Success = true,
                    Message = "Feeds synchronized successfully.",
                    TotalFeeds = count
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Success = false,
                    Message = "Feed synchronization failed.",
                    Error = ex.Message,
                    InnerError = ex.InnerException?.Message
                });
            }
        }
    }
}
