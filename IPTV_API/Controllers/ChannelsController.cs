using IPTV_Business.Services.Abstracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IPTV_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChannelsController : ControllerBase
    {
        private readonly IChannelSyncService _channelSyncService;

        public ChannelsController(IChannelSyncService channelSyncService)
        {
            _channelSyncService = channelSyncService;
        }

        [HttpPost("syncronize")]
        public async Task<IActionResult> SyncronizeChannels()
        {
            try
            {
                var count = await _channelSyncService.SyncChannelsAsync();

                return Ok(new
                {
                    Success = true,
                    Message = "Channels synchronized successfully.",
                    TotalChannels = count
                });
            }

            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Success = false,
                    Message = "Channel synchronization failed.",
                    Error = ex.Message,
                    InnerError = ex.InnerException?.Message
                });
            }
        }
    }
}
