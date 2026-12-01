using IPTV_Business.Services.Abstracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IPTV_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountriesController : ControllerBase
    {
        private readonly ICountrySyncService _countrySyncService;

        public CountriesController(ICountrySyncService countrySyncService)
        {
            _countrySyncService = countrySyncService;
        }

        [HttpPost("synchronize")]
        public async Task<IActionResult> SynchronizeCountries()
        {
            try
            {
                var count = await _countrySyncService.SyncCountriesAsync();

                return Ok(new
                {
                    Success = true,
                    Message = "Countries synchronized successfully.",
                    TotalCountries = count
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Success = false,
                    Message = "Country synchronization failed.",
                    Error = ex.Message,
                    InnerError = ex.InnerException?.Message
                });
            }
        }
    }
}
