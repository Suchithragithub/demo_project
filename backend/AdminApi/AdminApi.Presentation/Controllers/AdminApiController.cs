using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using AdminApi.Application.DTOs.Admin;
using AdminApi.Application.DTOs.Auth;
using AdminApi.Application.Interfaces;

namespace AdminApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminApiController : ControllerBase
    {
        private readonly IAdminApiService _adminApiService;
        private readonly ILogger<AdminApiController> _logger;

        public AdminApiController(
            IAdminApiService adminApiService,
            ILogger<AdminApiController> logger)
        {
            _adminApiService = adminApiService;
            _logger = logger;
        }

        /// <summary>
        /// Admin login endpoint
        /// </summary>
        /// <param name="request">Login credentials</param>
        /// <returns>Login result with authentication token</returns>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] AdminLoginDto request)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid login request received");
                return BadRequest(ModelState);
            }

            var result = await _adminApiService.LoginAsync(request);

            if (!result.Success)
            {
                _logger.LogWarning("Login failed for username: {Username}", request.Username);
                return Unauthorized(new { message = result.Message });
            }

            _logger.LogInformation("Admin logged in successfully: {Username}", request.Username);
            return Ok(result);
        }

        /// <summary>
        /// Change admin password
        /// </summary>
        /// <param name="request">Password change request containing current and new password</param>
        /// <returns>Result of password change operation</returns>
        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto request)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid change password request");
                return BadRequest(ModelState);
            }

            var result = await _adminApiService.ChangePasswordAsync(request);

            if (!result.Success)
            {
                _logger.LogWarning("Password change failed: {Message}", result.Message);
                return BadRequest(new { message = result.Message });
            }

            _logger.LogInformation("Admin password changed successfully");
            return Ok(result);
        }

        /// <summary>
        /// Admin logout endpoint
        /// </summary>
        /// <returns>Logout result</returns>
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            var result = await _adminApiService.LogoutAsync();

            if (!result.Success)
            {
                _logger.LogWarning("Logout failed: {Message}", result.Message);
                return BadRequest(new { message = result.Message });
            }

            _logger.LogInformation("Admin logged out successfully");
            return Ok(result);
        }
    }
}
