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
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategorySyncService categorySyncService, ICategoryService categoryService)
        {
            _categorySyncService = categorySyncService;
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();

            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(string id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);

            if (category == null)
                return NotFound();

            return Ok(category);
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
