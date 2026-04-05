using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using AdminApi.Application.DTOs.Admin;
using AdminApi.Application.DTOs.Auth;
using AdminApi.Application.Interfaces;
using AdminApi.Domain.Entities;
using AdminApi.Infrastructure.Data;

namespace AdminApi.Application.Services
{
    public class AdminApiService : IAdminApiService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AdminApiService> _logger;

        public AdminApiService(ApplicationDbContext context, ILogger<AdminApiService> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<ChangePasswordResultDto> ChangePasswordAsync(ChangePasswordDto request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.CurrentPassword) || 
                    string.IsNullOrWhiteSpace(request.NewPassword))
                {
                    _logger.LogWarning("Change password attempt with missing password fields");
                    return new ChangePasswordResultDto
                    {
                        Success = false,
                        Message = "Current password and new password are required"
                    };
                }

                // Verify current password exists
                var adminWithCurrentPassword = await _context.Admins
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.Password == request.CurrentPassword);

                if (adminWithCurrentPassword == null)
                {
                    _logger.LogWarning("Change password failed: Current password does not match");
                    return new ChangePasswordResultDto
                    {
                        Success = false,
                        Message = "Current password is incorrect"
                    };
                }

                // Update password
                var adminToUpdate = await _context.Admins
                    .FirstOrDefaultAsync(a => a.Id == adminWithCurrentPassword.Id);

                if (adminToUpdate == null)
                {
                    _logger.LogError("Admin record not found for password update");
                    return new ChangePasswordResultDto
                    {
                        Success = false,
                        Message = "Admin account not found"
                    };
                }

                adminToUpdate.Password = request.NewPassword;
                adminToUpdate.UpdationDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Password changed successfully for admin ID: {AdminId}", adminToUpdate.Id);

                return new ChangePasswordResultDto
                {
                    Success = true,
                    Message = "Password changed successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while changing password");
                return new ChangePasswordResultDto
                {
                    Success = false,
                    Message = "An error occurred while changing password"
                };
            }
        }

        // public async Task<AdminLoginResultDto> LoginAsync(Auth.AdminLoginDto request)
        public async Task<AdminLoginResultDto> LoginAsync(AdminLoginDto request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Username) || 
                    string.IsNullOrWhiteSpace(request.Password))
                {
                    _logger.LogWarning("Login attempt with missing credentials");
                    return new AdminLoginResultDto
                    {
                        Success = false,
                        Message = "Username and password are required"
                    };
                }

                var admin = await _context.Admins
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.Username == request.Username && a.Password == request.Password);

                if (admin == null)
                {
                    _logger.LogWarning("Failed login attempt for username: {Username}", request.Username);
                    return new AdminLoginResultDto
                    {
                        Success = false,
                        Message = "Invalid username or password"
                    };
                }

                _logger.LogInformation("Successful login for admin: {Username}", request.Username);

                return new AdminLoginResultDto
                {
                    Success = true,
                    Message = "Login successful",
                    AdminId = admin.Id,
                    Username = admin.Username
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during login for username: {Username}", request.Username);
                return new AdminLoginResultDto
                {
                    Success = false,
                    Message = "An error occurred during login"
                };
            }
        }

        public async Task<LogoutResultDto> LogoutAsync()
        {
            try
            {
                // In the original PHP, logout simply clears the session
                // In a stateless API, this would typically involve invalidating a token
                // or clearing session data on the client side
                // Here we just return a success message
                _logger.LogInformation("Admin logout processed");

                return new LogoutResultDto
                {
                    Success = true,
                    Message = "You have successfully logged out"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during logout");
                return new LogoutResultDto
                {
                    Success = false,
                    Message = "An error occurred during logout"
                };
            }
        }
    }
}