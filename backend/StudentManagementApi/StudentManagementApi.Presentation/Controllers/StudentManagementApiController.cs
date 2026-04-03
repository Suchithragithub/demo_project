using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using StudentManagementApi.Application.DTOs;
using StudentManagementApi.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudentManagementApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudentManagementApiController : ControllerBase
    {
        private readonly IStudentManagementApiService _service;
        private readonly ILogger<StudentManagementApiController> _logger;

        public StudentManagementApiController(
            IStudentManagementApiService service,
            ILogger<StudentManagementApiController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Admin: Check if student registration number is available
        /// </summary>
        [HttpGet("admin/check-availability/{regno}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetStudentsFromCheckAvailability1(string regno)
        {
            try
            {
                var isAvailable = await _service.CheckStudentRegistrationAvailabilityAsync(regno);
                return Ok(new { available = isAvailable });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking student registration availability for {Regno}", regno);
                return BadRequest(new { message = "Error checking availability" });
            }
        }

        /// <summary>
        /// Admin: Update student profile (name, photo, CGPA)
        /// </summary>
        [HttpPut("admin/edit-student-profile")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStudentsFromEditStudentProfile1([FromBody] UpdateStudentProfileRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.StudentRegno))
                    return BadRequest(new { message = "Student registration number is required" });

                var success = await _service.UpdateStudentProfileAsync(
                    request.StudentRegno,
                    request.StudentName,
                    request.Photo,
                    request.Cgpa ?? 0);

                if (success)
                    return Ok(new { message = "Student profile updated successfully" });

                return NotFound(new { message = "Student not found" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating student profile for {Regno}", request.StudentRegno);
                return BadRequest(new { message = "Error updating student profile" });
            }
        }

        /// <summary>
        /// Admin: Get student details by registration number
        /// </summary>
        [HttpGet("admin/student/{regid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetStudentsFromEditStudentProfile2(string regid)
        {
            try
            {
                var student = await _service.GetStudentByRegnoAsync(regid);
                if (student == null)
                    return NotFound(new { message = "Student not found" });

                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving student {RegId}", regid);
                return BadRequest(new { message = "Error retrieving student" });
            }
        }

        /// <summary>
        /// Admin: Delete student by registration number
        /// </summary>
        [HttpDelete("admin/student/{regno}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteStudentsFromManageStudents1(string regno)
        {
            try
            {
                var success = await _service.DeleteStudentAsync(regno);
                if (success)
                    return Ok(new { message = "Student deleted successfully" });

                return NotFound(new { message = "Student not found" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting student {Regno}", regno);
                return BadRequest(new { message = "Error deleting student" });
            }
        }

        /// <summary>
        /// Admin: Reset student password
        /// </summary>
        [HttpPut("admin/reset-password")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStudentsFromManageStudents2([FromBody] ResetPasswordRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.StudentRegno) || string.IsNullOrWhiteSpace(request.NewPassword))
                    return BadRequest(new { message = "Student registration number and new password are required" });

                var success = await _service.ResetStudentPasswordAsync(request.StudentRegno, request.NewPassword);
                if (success)
                    return Ok(new { message = "Password reset successfully" });

                return NotFound(new { message = "Student not found" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resetting password for {Regno}", request.StudentRegno);
                return BadRequest(new { message = "Error resetting password" });
            }
        }

        /// <summary>
        /// Admin: Get all students
        /// </summary>
        [HttpGet("admin/students")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllStudentsFromManageStudents3()
        {
            try
            {
                var students = await _service.GetAllStudentsAsync();
                return Ok(students);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all students");
                return BadRequest(new { message = "Error retrieving students" });
            }
        }

        /// <summary>
        /// Admin: Register new student
        /// </summary>
        [HttpPost("admin/register-student")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateStudentsFromStudentRegistration1([FromBody] RegisterStudentRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.StudentName) ||
                    string.IsNullOrWhiteSpace(request.StudentRegno) ||
                    string.IsNullOrWhiteSpace(request.Password) ||
                    string.IsNullOrWhiteSpace(request.Pincode))
                {
                    return BadRequest(new { message = "All fields are required" });
                }

                var student = await _service.CreateStudentAsync(
                    request.StudentName,
                    request.StudentRegno,
                    request.Password,
                    request.Pincode);

                return Ok(new { message = "Student registered successfully", student });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registering student {Regno}", request.StudentRegno);
                return BadRequest(new { message = "Error registering student" });
            }
        }

        /// <summary>
        /// Admin: Get all user logs
        /// </summary>
        [HttpGet("admin/user-logs")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllUserlogFromUserLog1()
        {
            try
            {
                var logs = await _service.GetAllUserLogsAsync();
                return Ok(logs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user logs");
                return BadRequest(new { message = "Error retrieving user logs" });
            }
        }

        /// <summary>
        /// Student: Verify current password
        /// </summary>
        [HttpPost("change-password/verify")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetStudentsFromChangePassword1([FromBody] VerifyPasswordRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Password))
                    return BadRequest(new { message = "Password is required" });

                var student = await _service.GetStudentByPasswordAsync(request.Password);
                if (student == null)
                    return NotFound(new { message = "Invalid password" });

                return Ok(new { valid = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying password");
                return BadRequest(new { message = "Error verifying password" });
            }
        }

        /// <summary>
        /// Student: Change password
        /// </summary>
        [HttpPut("change-password")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> UpdateStudentsFromChangePassword2([FromBody] ChangePasswordRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.StudentRegno) || string.IsNullOrWhiteSpace(request.NewPassword))
                    return BadRequest(new { message = "Student registration number and new password are required" });

                var success = await _service.UpdateStudentPasswordAsync(request.StudentRegno, request.NewPassword);
                if (success)
                    return Ok(new { message = "Password changed successfully" });

                return NotFound(new { message = "Student not found" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing password for {Regno}", request.StudentRegno);
                return BadRequest(new { message = "Error changing password" });
            }
        }

        /// <summary>
        /// Student: Login authentication
        /// </summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> GetStudentsFromIndex1([FromBody] LoginRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Regno) || string.IsNullOrWhiteSpace(request.Password))
                    return BadRequest(new { message = "Registration number and password are required" });

                var student = await _service.AuthenticateStudentAsync(request.Regno, request.Password);
                if (student == null)
                    return Unauthorized(new { message = "Invalid credentials" });

                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error authenticating student {Regno}", request.Regno);
                return BadRequest(new { message = "Error during authentication" });
            }
        }

        /// <summary>
        /// Student: Create user log entry on login
        /// </summary>
        [HttpPost("user-log")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> CreateUserlogFromIndex2([FromBody] CreateUserLogRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.StudentRegno))
                    return BadRequest(new { message = "Student registration number is required" });

                var userIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? request.UserIp ?? "unknown";
                var log = await _service.CreateUserLogAsync(request.StudentRegno, userIp, request.Status);

                return Ok(new { message = "User log created successfully", log });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user log for {Regno}", request.StudentRegno);
                return BadRequest(new { message = "Error creating user log" });
            }
        }

        /// <summary>
        /// Student: Update user log on logout
        /// </summary>
        [HttpPut("logout")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> UpdateUserlogFromLogout1([FromBody] LogoutRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.StudentRegno))
                    return BadRequest(new { message = "Student registration number is required" });

                var logoutDate = request.LogoutDate ?? DateTime.UtcNow;
                var success = await _service.UpdateUserLogLogoutAsync(request.StudentRegno, logoutDate);

                if (success)
                    return Ok(new { message = "Logout recorded successfully" });

                return NotFound(new { message = "User log not found" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating logout for {Regno}", request.StudentRegno);
                return BadRequest(new { message = "Error recording logout" });
            }
        }

        /// <summary>
        /// Student: Update own profile
        /// </summary>
        [HttpPut("my-profile")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> UpdateStudentsFromMyProfile1([FromBody] UpdateStudentProfileRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.StudentRegno))
                    return BadRequest(new { message = "Student registration number is required" });

                var success = await _service.UpdateStudentProfileAsync(
                    request.StudentRegno,
                    request.StudentName,
                    request.Photo,
                    request.Cgpa);

                if (success)
                    return Ok(new { message = "Profile updated successfully" });

                return NotFound(new { message = "Student not found" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile for {Regno}", request.StudentRegno);
                return BadRequest(new { message = "Error updating profile" });
            }
        }

        /// <summary>
        /// Student: Get own profile
        /// </summary>
        [HttpGet("my-profile/{regno}")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetStudentsFromMyProfile2(string regno)
        {
            try
            {
                var student = await _service.GetStudentByRegnoAsync(regno);
                if (student == null)
                    return NotFound(new { message = "Student not found" });

                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving profile for {Regno}", regno);
                return BadRequest(new { message = "Error retrieving profile" });
            }
        }

        /// <summary>
        /// Student: Verify pincode
        /// </summary>
        [HttpPost("pincode-verification")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetStudentsFromPincodeVerification1([FromBody] VerifyPincodeRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Pincode))
                    return BadRequest(new { message = "Pincode is required" });

                var students = await _service.GetStudentsByPincodeAsync(request.Pincode);
                if (students == null || !students.Any())
                    return NotFound(new { message = "Invalid pincode" });

                return Ok(new { valid = true, students });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying pincode");
                return BadRequest(new { message = "Error verifying pincode" });
            }
        }
    }

    // Request DTOs
    public class UpdateStudentProfileRequest
    {
        public string StudentRegno { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string? Photo { get; set; }
        public decimal? Cgpa { get; set; }
    }

    public class ResetPasswordRequest
    {
        public string StudentRegno { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }

    public class RegisterStudentRequest
    {
        public string StudentName { get; set; } = string.Empty;
        public string StudentRegno { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Pincode { get; set; } = string.Empty;
    }

    public class VerifyPasswordRequest
    {
        public string Password { get; set; } = string.Empty;
    }

    public class ChangePasswordRequest
    {
        public string StudentRegno { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
    }

    public class LoginRequest
    {
        public string Regno { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class CreateUserLogRequest
    {
        public string StudentRegno { get; set; } = string.Empty;
        public string? UserIp { get; set; }
        public int Status { get; set; }
    }

    public class LogoutRequest
    {
        public string StudentRegno { get; set; } = string.Empty;
        public DateTime? LogoutDate { get; set; }
    }

    public class VerifyPincodeRequest
    {
        public string Pincode { get; set; } = string.Empty;
    }
}
