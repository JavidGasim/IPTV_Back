using IPTV_Business.Services.Abstracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IPTV_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategorySyncService _categorySyncService;

        public CategoriesController(ICategorySyncService categorySyncService)
        {
            _categorySyncService = categorySyncService;
        }

        [HttpPost("synchronize")]
        public async Task<IActionResult> SynchronizeCategories()
        {
            try
            {
                var count = await _categorySyncService.SyncCategoriesAsync();

                return Ok(new
                {
                    Success = true,
                    Message = "Categories synchronized successfully.",
                    TotalCategories = count
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Success = false,
                    Message = "Category synchronization failed.",
                    Error = ex.Message,
                    InnerError = ex.InnerException?.Message
                });
            }
        }
    }
}
