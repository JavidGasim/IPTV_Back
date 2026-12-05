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
        private readonly IChannelService _channelService;

        public ChannelsController(
            IChannelSyncService channelSyncService,
            IChannelService channelService)
        {
            _channelSyncService = channelSyncService;
            _channelService = channelService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllChannels(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 24,
            [FromQuery] string? search = null,
            [FromQuery] string? country = null,
            [FromQuery] string? category = null)
        {
            if (page < 1)
                return BadRequest("Page must be greater than 0.");

            if (pageSize < 1 || pageSize > 100)
                return BadRequest("PageSize must be between 1 and 100.");

            var channels = await _channelService.GetAllChannelsAsync(
                page,
                pageSize,
                search,
                country,
                category
            );

            return Ok(channels);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetChannelById(string id)
        {
            var channel = await _channelService.GetChannelByIdAsync(id);

            if (channel == null)
                return NotFound();

            return Ok(channel);
        }

        [HttpGet("category/{category}")]
        public async Task<IActionResult> GetChannelsByCategory(string category)
        {
            var channels = await _channelService.GetChannelsByCategoryAsync(category);

            return Ok(channels);
        }

        [HttpGet("country/{countryCode}")]
        public async Task<IActionResult> GetChannelsByCountry(string countryCode)
        {
            var channels = await _channelService.GetChannelsByCountryAsync(countryCode);

            return Ok(channels);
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
