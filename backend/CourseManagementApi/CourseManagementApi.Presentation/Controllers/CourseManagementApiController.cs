using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using CourseManagementApi.Application.DTOs.Admin;
using CourseManagementApi.Application.Interfaces;

namespace CourseManagementApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class CourseManagementApiController : ControllerBase
    {
        private readonly ICourseManagementApiService _courseManagementApiService;
        private readonly ILogger<CourseManagementApiController> _logger;

        public CourseManagementApiController(
            ICourseManagementApiService courseManagementApiService,
            ILogger<CourseManagementApiController> logger)
        {
            _courseManagementApiService = courseManagementApiService;
            _logger = logger;
        }

        /// <summary>
        /// Creates a new course
        /// </summary>
        /// <param name="request">Course creation details</param>
        /// <returns>Created course response</returns>
        [HttpPost]
        public async Task<IActionResult> CreateCourse([FromBody] CreateCourseDto request)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for CreateCourse request");
                return BadRequest(ModelState);
            }

            var result = await _courseManagementApiService.CreateCourseAsync(request);
            
            if (!result.Success)
            {
                _logger.LogWarning("Failed to create course: {Message}", result.Message);
                return BadRequest(result);
            }

            _logger.LogInformation("Course created successfully with ID: {CourseId}", result.CourseId);
            return Ok(result);
        }

        /// <summary>
        /// Deletes a course by ID
        /// </summary>
        /// <param name="id">Course ID to delete</param>
        /// <returns>Delete operation result</returns>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            if (id <= 0)
            {
                _logger.LogWarning("Invalid course ID provided for deletion: {Id}", id);
                return BadRequest("Invalid course ID");
            }

            var result = await _courseManagementApiService.DeleteCourseAsync(id);
            
            if (!result.Success)
            {
                _logger.LogWarning("Failed to delete course {Id}: {Message}", id, result.Message);
                return NotFound(result);
            }

            _logger.LogInformation("Course {Id} deleted successfully", id);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves all courses
        /// </summary>
        /// <returns>List of all courses</returns>
        [HttpGet]
        public async Task<IActionResult> GetAllCourses()
        {
            var courses = await _courseManagementApiService.GetAllCoursesAsync();
            
            _logger.LogInformation("Retrieved all courses");
            return Ok(courses);
        }

        /// <summary>
        /// Updates an existing course
        /// </summary>
        /// <param name="id">Course ID to update</param>
        /// <param name="request">Updated course details</param>
        /// <returns>Update operation result</returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCourse(int id, [FromBody] UpdateCourseDto request)
        {
            if (id <= 0)
            {
                _logger.LogWarning("Invalid course ID provided for update: {Id}", id);
                return BadRequest("Invalid course ID");
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for UpdateCourse request");
                return BadRequest(ModelState);
            }

            var result = await _courseManagementApiService.UpdateCourseAsync(id, request);
            
            if (!result.Success)
            {
                _logger.LogWarning("Failed to update course {Id}: {Message}", id, result.Message);
                return NotFound(result);
            }

            _logger.LogInformation("Course {Id} updated successfully", id);
            return Ok(result);
        }

        /// <summary>
        /// Retrieves a specific course by ID
        /// </summary>
        /// <param name="id">Course ID to retrieve</param>
        /// <returns>Course details</returns>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCourseById(int id)
        {
            if (id <= 0)
            {
                _logger.LogWarning("Invalid course ID provided: {Id}", id);
                return BadRequest("Invalid course ID");
            }

            var course = await _courseManagementApiService.GetCourseByIdAsync(id);
            
            if (course == null)
            {
                _logger.LogWarning("Course {Id} not found", id);
                return NotFound(new { Message = $"Course with ID {id} not found" });
            }

            _logger.LogInformation("Retrieved course {Id}", id);
            return Ok(course);
        }
    }
}
