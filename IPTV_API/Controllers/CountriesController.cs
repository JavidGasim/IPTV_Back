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
        private readonly ICountriesService _countriesService;

        public CountriesController(ICountrySyncService countrySyncService, ICountriesService countriesService)
        {
            _countrySyncService = countrySyncService;
            _countriesService = countriesService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCountries()
        {
            var countries = await _countriesService.GetAllCountriesAsync();
            return Ok(countries);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCountryById(string id)
        {
            var country = await _countriesService.GetCountryByIdAsync(id);
            if (country == null)
                return NotFound();
            return Ok(country);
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
