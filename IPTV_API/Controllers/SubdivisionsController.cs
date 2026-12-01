using IPTV_Business.Services.Abstracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IPTV_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubdivisionsController : ControllerBase
    {
        private readonly ISubdivisionsSyncService _subdivisionsSyncService;

        public SubdivisionsController(
            ISubdivisionsSyncService subdivisionsSyncService)
        {
            _subdivisionsSyncService = subdivisionsSyncService;
        }

        [HttpPost("synchronize")]
        public async Task<IActionResult> Synchronize()
        {
            try
            {
                var total = await _subdivisionsSyncService
                    .SyncSubdivisionsAsync();

                return Ok(new
                {
                    success = true,
                    message = "Subdivisions synchronized successfully.",
                    total
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Subdivisions synchronization failed.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }
    }
}
