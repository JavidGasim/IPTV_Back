using IPTV_Business.Services.Abstracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IPTV_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StreamsController : ControllerBase
    {
        private readonly IStreamsSyncService _streamsSyncService;
        private readonly IStreamsService _streamsService;

        public StreamsController(IStreamsSyncService streamsSyncService, IStreamsService streamsService)
        {
            _streamsSyncService = streamsSyncService;
            _streamsService = streamsService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStreams()
        {
            var streams = await _streamsService.GetAllStreamsAsync();
            return Ok(streams);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStreamById(string id)
        {
            var stream = await _streamsService.GetStreamByIdAsync(id);

            if (stream == null)
                return NotFound();

            return Ok(stream);
        }

        [HttpGet("channel/{channelId}")]
        public async Task<IActionResult> GetStreamsByChannel(string channelId)
        {
            var streams = await _streamsService.GetStreamsByChannelAsync(channelId);
            return Ok(streams);
        }

        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetStreamsByCategory(string categoryId)
        {
            var streams = await _streamsService.GetStreamsByCategoryAsync(categoryId);
            return Ok(streams);
        }

        [HttpGet("country/{countryCode}")]
        public async Task<IActionResult> GetStreamsByCountry(string countryCode)
        {
            var streams = await _streamsService.GetStreamsByCountryAsync(countryCode);
            return Ok(streams);
        }

        [HttpGet("region/{regionCode}")]
        public async Task<IActionResult> GetStreamsByRegion(string regionCode)
        {
            var streams = await _streamsService.GetStreamsByRegionAsync(regionCode);
            return Ok(streams);
        }

        [HttpGet("blocklisted")]
        public async Task<IActionResult> GetBlocklistedStreams()
        {
            var streams = await _streamsService.GetBlocklistedStreamsAsync();
            return Ok(streams);
        }

        [HttpPost("synchronize")]
        public async Task<IActionResult> Synchronize()
        {
            try
            {
                var total = await _streamsSyncService.SyncStreamsAsync();

                return Ok(new
                {
                    success = true,
                    message = "Streams synchronized successfully.",
                    total
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Streams synchronization failed.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }
    }
}
