using IPTV_Business.Services.Abstracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IPTV_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlocklistController : ControllerBase
    {
        private readonly IBlocklistSyncService _blocklistSyncService;

        public BlocklistController(IBlocklistSyncService blocklistSyncService)
        {
            _blocklistSyncService = blocklistSyncService;
        }

        [HttpPost("synchronize")]
        public async Task<IActionResult> Synchronize()
        {
            try
            {
                var total = await _blocklistSyncService.SyncBlocklistAsync();

                return Ok(new
                {
                    success = true,
                    message = "Blocklist synchronized successfully.",
                    total
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Blocklist synchronization failed.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }
    }
}
