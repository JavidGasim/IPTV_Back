using IPTV_Business.Services.Abstracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace IPTV_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;
        private readonly IActivityQueryService _activityQueryService;

        public AdminController(
            IAdminService adminService,
            IActivityQueryService activityQueryService)
        {
            _adminService = adminService;
            _activityQueryService = activityQueryService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(
            [FromBody] AdminRegisterRequest request)
        {
            try
            {
                await _adminService.RegisterAsync(
                    request.Email,
                    request.Password);

                return Ok(new
                {
                    message = "Registration request sent to Owner."
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] AdminLoginRequest request)
        {
            var token = await _adminService.LoginAsync(
                request.Email,
                request.Password);

            if (token == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }

            return Ok(new
            {
                token
            });
        }

        [Authorize(Roles = "Owner")]
        [HttpGet("pending-registrations")]
        public async Task<IActionResult> GetPendingRegistrations()
        {
            var requests = await _adminService.GetPendingRequestsAsync();

            return Ok(requests);
        }

        [Authorize(Roles = "Owner")]
        [HttpPost("approve-registration")]
        public async Task<IActionResult> ApproveRegistration(
    [FromBody] AdminApprovalRequest request)
        {
            var approved = await _adminService.ApproveRegistrationAsync(
                request.Email,
                request.ApprovalCode);

            if (!approved)
            {
                return BadRequest(new
                {
                    message = "Invalid or expired approval code."
                });
            }

            return Ok(new
            {
                message = "Admin registration approved successfully."
            });
        }

        [Authorize(Roles = "Owner")]
        [HttpPost("reject-registration")]
        public async Task<IActionResult> RejectRegistration(
            [FromBody] AdminRejectRequest request)
        {
            try
            {
                await _adminService.RejectRegistrationAsync(request.Email);

                return Ok(new
                {
                    message = "Registration rejected successfully."
                });
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }


        [Authorize(Roles = "Admin,Owner")]
        [HttpGet("activity-logs")]
        public async Task<IActionResult> GetActivityLogs(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? platform = null,
            [FromQuery] DateTime? from = null,
            [FromQuery] DateTime? to = null,
            [FromQuery] string? ipAddress = null,
            [FromQuery] string? country = null,
            [FromQuery] string? city = null)
        {
            if (page < 1)
                return BadRequest(new { message = "Page must be greater than 0." });

            if (pageSize < 1 || pageSize > 100)
                return BadRequest(new { message = "Page size must be between 1 and 100." });

            if (from.HasValue && to.HasValue && from.Value >= to.Value)
                return BadRequest(new { message = "The 'from' date must be earlier than the 'to' date." });

            if (!string.IsNullOrWhiteSpace(platform) &&
                !new[] { "Web", "Tizen" }.Contains(platform, StringComparer.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Platform must be Web or Tizen." });
            }

            var result = await _activityQueryService.GetLogsAsync(
                page,
                pageSize,
                platform,
                from,
                to,
                ipAddress,
                country,
                city);

            return Ok(new
            {
                result.TotalCount,
                Page = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling((double)result.TotalCount / pageSize),
                Items = result.Items
            });
        }

    }

    public class AdminRegisterRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class AdminLoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class AdminApprovalRequest
    {
        public string Email { get; set; } = string.Empty;
        public string ApprovalCode { get; set; } = string.Empty;
    }

    public class AdminRejectRequest
    {
        public string Email { get; set; } = string.Empty;
    }
}
