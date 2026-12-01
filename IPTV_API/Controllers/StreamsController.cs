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

        public StreamsController(IStreamsSyncService streamsSyncService)
        {
            _streamsSyncService = streamsSyncService;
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
