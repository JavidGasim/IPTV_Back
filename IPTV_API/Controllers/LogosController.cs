using IPTV_Business.Services.Abstracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IPTV_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogosController : ControllerBase
    {
        private readonly ILogosSyncService _logosSyncService;
        private readonly ILogoService _logoService;         

        public LogosController(ILogosSyncService logosSyncService, ILogoService logoService)
        {
            _logosSyncService = logosSyncService;
            _logoService = logoService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLogos()
        {
            var logos = await _logoService.GetAllLogosAsync();
            return Ok(logos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetLogoById(string id)
        {
            var logo = await _logoService.GetLogoByIdAsync(id);
            if (logo == null)
            {
                return NotFound();
            }
            return Ok(logo);
        }

        [HttpPost("synchronize")]
        public async Task<IActionResult> Synchronize()
        {
            try
            {
                var total = await _logosSyncService.SyncLogosAsync();

                return Ok(new
                {
                    success = true,
                    message = "Logos synchronized successfully.",
                    total
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Logos synchronization failed.",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }
    }
}
