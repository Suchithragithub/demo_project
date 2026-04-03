using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using AcademicReferenceApi.Application.Interfaces;
using AcademicReferenceApi.Application.DTOs;

namespace AcademicReferenceApi.Presentation.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/[controller]")]
    [ApiController]
    public class AcademicReferenceApiController : ControllerBase
    {
        private readonly IAcademicReferenceApiService _service;
        private readonly ILogger<AcademicReferenceApiController> _logger;

        public AcademicReferenceApiController(
            IAcademicReferenceApiService service,
            ILogger<AcademicReferenceApiController> logger)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // Department Endpoints

        [HttpPost("departments")]
        public async Task<IActionResult> CreateDepartment([FromBody] CreateDepartmentRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request?.DepartmentName))
                {
                    return BadRequest("Department name is required.");
                }

                var department = await _service.CreateDepartmentAsync(request.DepartmentName);
                return Ok(department);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating department");
                return BadRequest("Failed to create department.");
            }
        }

        [HttpDelete("departments/{id}")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            try
            {
                var result = await _service.DeleteDepartmentAsync(id);
                if (!result)
                {
                    return NotFound($"Department with ID {id} not found.");
                }
                return Ok(new { message = "Department deleted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting department with ID {Id}", id);
                return BadRequest("Failed to delete department.");
            }
        }

        [HttpGet("departments")]
        public async Task<IActionResult> GetAllDepartments()
        {
            try
            {
                var departments = await _service.GetAllDepartmentsAsync();
                return Ok(departments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving departments");
                return BadRequest("Failed to retrieve departments.");
            }
        }

        // Level Endpoints

        [HttpPost("levels")]
        public async Task<IActionResult> CreateLevel([FromBody] CreateLevelRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request?.LevelName))
                {
                    return BadRequest("Level name is required.");
                }

                var level = await _service.CreateLevelAsync(request.LevelName);
                return Ok(level);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating level");
                return BadRequest("Failed to create level.");
            }
        }

        [HttpDelete("levels/{id}")]
        public async Task<IActionResult> DeleteLevel(int id)
        {
            try
            {
                var result = await _service.DeleteLevelAsync(id);
                if (!result)
                {
                    return NotFound($"Level with ID {id} not found.");
                }
                return Ok(new { message = "Level deleted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting level with ID {Id}", id);
                return BadRequest("Failed to delete level.");
            }
        }

        [HttpGet("levels")]
        public async Task<IActionResult> GetAllLevels()
        {
            try
            {
                var levels = await _service.GetAllLevelsAsync();
                return Ok(levels);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving levels");
                return BadRequest("Failed to retrieve levels.");
            }
        }

        // Semester Endpoints

        [HttpPost("semesters")]
        public async Task<IActionResult> CreateSemester([FromBody] CreateSemesterRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request?.SemesterName))
                {
                    return BadRequest("Semester name is required.");
                }

                var semester = await _service.CreateSemesterAsync(request.SemesterName);
                return Ok(semester);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating semester");
                return BadRequest("Failed to create semester.");
            }
        }

        [HttpDelete("semesters/{id}")]
        public async Task<IActionResult> DeleteSemester(int id)
        {
            try
            {
                var result = await _service.DeleteSemesterAsync(id);
                if (!result)
                {
                    return NotFound($"Semester with ID {id} not found.");
                }
                return Ok(new { message = "Semester deleted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting semester with ID {Id}", id);
                return BadRequest("Failed to delete semester.");
            }
        }

        [HttpGet("semesters")]
        public async Task<IActionResult> GetAllSemesters()
        {
            try
            {
                var semesters = await _service.GetAllSemestersAsync();
                return Ok(semesters);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving semesters");
                return BadRequest("Failed to retrieve semesters.");
            }
        }

        // Session Endpoints

        [HttpPost("sessions")]
        public async Task<IActionResult> CreateSession([FromBody] CreateSessionRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request?.SessionName))
                {
                    return BadRequest("Session name is required.");
                }

                var session = await _service.CreateSessionAsync(request.SessionName);
                return Ok(session);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating session");
                return BadRequest("Failed to create session.");
            }
        }

        [HttpDelete("sessions/{id}")]
        public async Task<IActionResult> DeleteSession(int id)
        {
            try
            {
                var result = await _service.DeleteSessionAsync(id);
                if (!result)
                {
                    return NotFound($"Session with ID {id} not found.");
                }
                return Ok(new { message = "Session deleted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting session with ID {Id}", id);
                return BadRequest("Failed to delete session.");
            }
        }

        [HttpGet("sessions")]
        public async Task<IActionResult> GetAllSessions()
        {
            try
            {
                var sessions = await _service.GetAllSessionsAsync();
                return Ok(sessions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving sessions");
                return BadRequest("Failed to retrieve sessions.");
            }
        }
    }

    // Request DTOs
    public class CreateDepartmentRequest
    {
        public string DepartmentName { get; set; }
    }

    public class CreateLevelRequest
    {
        public string LevelName { get; set; }
    }

    public class CreateSemesterRequest
    {
        public string SemesterName { get; set; }
    }

    public class CreateSessionRequest
    {
        public string SessionName { get; set; }
    }
}