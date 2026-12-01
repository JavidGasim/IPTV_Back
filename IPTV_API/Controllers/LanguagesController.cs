using IPTV_Business.Services.Abstracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IPTV_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LanguagesController : ControllerBase
    {
        private readonly ILanguageSyncService _languageSyncService;

        public LanguagesController(ILanguageSyncService languageSyncService)
        {
            _languageSyncService = languageSyncService;
        }

        [HttpPost("synchronize")]
        public async Task<IActionResult> SynchronizeLanguages()
        {
            try
            {
                var count = await _languageSyncService.SyncLanguagesAsync();

                return Ok(new
                {
                    Success = true,
                    Message = "Languages synchronized successfully.",
                    TotalLanguages = count
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Success = false,
                    Message = "Language synchronization failed.",
                    Error = ex.Message,
                    InnerError = ex.InnerException?.Message
                });
            }
        }
    }
}
