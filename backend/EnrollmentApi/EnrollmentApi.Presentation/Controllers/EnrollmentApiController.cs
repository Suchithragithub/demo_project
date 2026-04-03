using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using EnrollmentApi.Application.Interfaces;
using EnrollmentApi.Application.Models;

namespace EnrollmentApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EnrollmentApiController : ControllerBase
    {
        private readonly IEnrollmentApiService _enrollmentApiService;
        private readonly ILogger<EnrollmentApiController> _logger;

        public EnrollmentApiController(
            IEnrollmentApiService enrollmentApiService,
            ILogger<EnrollmentApiController> logger)
        {
            _enrollmentApiService = enrollmentApiService;
            _logger = logger;
        }

        /// <summary>
        /// Get enrollment history with course details (Admin view)
        /// </summary>
        [HttpGet("admin/enroll-history")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAdminEnrollmentHistory()
        {
            _logger.LogInformation("Getting admin enrollment history");
            var enrollments = await _enrollmentApiService.GetEnrollmentHistoryAsync();
            return Ok(enrollments);
        }

        /// <summary>
        /// Get printable enrollment details by course ID (Admin)
        /// </summary>
        [HttpGet("admin/print/{courseId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAdminPrintableEnrollments(int courseId)
        {
            _logger.LogInformation("Getting printable enrollments for course {CourseId}", courseId);
            var enrollments = await _enrollmentApiService.GetPrintableEnrollmentsByCourseAsync(courseId);
            return Ok(enrollments);
        }

        /// <summary>
        /// Check if student is already enrolled in a course
        /// </summary>
        [HttpGet("check-availability/enrollment")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> CheckStudentEnrollment([FromQuery] int courseId, [FromQuery] string studentRegno)
        {
            _logger.LogInformation("Checking enrollment for student {StudentRegno} in course {CourseId}", studentRegno, courseId);
            
            if (string.IsNullOrWhiteSpace(studentRegno))
            {
                return BadRequest("Student registration number is required");
            }

            var exists = await _enrollmentApiService.CheckStudentEnrollmentExistsAsync(courseId, studentRegno);
            return Ok(new { exists });
        }

        /// <summary>
        /// Get total enrollment count for a course
        /// </summary>
        [HttpGet("check-availability/count/{courseId}")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetCourseEnrollmentCount(int courseId)
        {
            _logger.LogInformation("Getting enrollment count for course {CourseId}", courseId);
            var count = await _enrollmentApiService.GetCourseEnrollmentCountAsync(courseId);
            return Ok(new { count });
        }

        /// <summary>
        /// Get seat limit for a course
        /// </summary>
        [HttpGet("check-availability/seats/{courseId}")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetCourseSeatLimit(int courseId)
        {
            _logger.LogInformation("Getting seat limit for course {CourseId}", courseId);
            var seatLimit = await _enrollmentApiService.GetCourseSeatLimitAsync(courseId);
            
            if (seatLimit == null)
            {
                return NotFound("Course not found");
            }

            return Ok(new { seatLimit });
        }

        /// <summary>
        /// Get enrollment history for a specific student
        /// </summary>
        [HttpGet("enroll-history/{studentRegno}")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetStudentEnrollmentHistory(string studentRegno)
        {
            _logger.LogInformation("Getting enrollment history for student {StudentRegno}", studentRegno);
            
            if (string.IsNullOrWhiteSpace(studentRegno))
            {
                return BadRequest("Student registration number is required");
            }

            var enrollments = await _enrollmentApiService.GetEnrollmentHistoryByStudentAsync(studentRegno);
            return Ok(enrollments);
        }

        /// <summary>
        /// Create a new course enrollment
        /// </summary>
        [HttpPost("enroll")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> CreateEnrollment([FromBody] CreateEnrollmentRequest request)
        {
            _logger.LogInformation("Creating enrollment for student {StudentRegno} in course {CourseId}", request.StudentRegno, request.Course);
            
            if (string.IsNullOrWhiteSpace(request.StudentRegno))
            {
                return BadRequest("Student registration number is required");
            }

            if (string.IsNullOrWhiteSpace(request.Pincode))
            {
                return BadRequest("PIN code is required");
            }

            try
            {
                var enrollment = await _enrollmentApiService.CreateEnrollmentAsync(
                    request.StudentRegno,
                    request.Pincode,
                    request.Session,
                    request.Department,
                    request.Level,
                    request.Course,
                    request.Semester);

                return Ok(enrollment);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error creating enrollment for student {StudentRegno}", request.StudentRegno);
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Get student details by registration number
        /// </summary>
        [HttpGet("student/{studentRegno}")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetStudentByRegno(string studentRegno)
        {
            _logger.LogInformation("Getting student details for {StudentRegno}", studentRegno);
            
            if (string.IsNullOrWhiteSpace(studentRegno))
            {
                return BadRequest("Student registration number is required");
            }

            var student = await _enrollmentApiService.GetStudentByRegnoAsync(studentRegno);
            
            if (student == null)
            {
                return NotFound("Student not found");
            }

            return Ok(student);
        }

        /// <summary>
        /// Get all sessions
        /// </summary>
        [HttpGet("sessions")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetAllSessions()
        {
            _logger.LogInformation("Getting all sessions");
            var sessions = await _enrollmentApiService.GetAllSessionsAsync();
            return Ok(sessions);
        }

        /// <summary>
        /// Get all departments
        /// </summary>
        [HttpGet("departments")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetAllDepartments()
        {
            _logger.LogInformation("Getting all departments");
            var departments = await _enrollmentApiService.GetAllDepartmentsAsync();
            return Ok(departments);
        }

        /// <summary>
        /// Get all levels
        /// </summary>
        [HttpGet("levels")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetAllLevels()
        {
            _logger.LogInformation("Getting all levels");
            var levels = await _enrollmentApiService.GetAllLevelsAsync();
            return Ok(levels);
        }

        /// <summary>
        /// Get all semesters
        /// </summary>
        [HttpGet("semesters")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetAllSemesters()
        {
            _logger.LogInformation("Getting all semesters");
            var semesters = await _enrollmentApiService.GetAllSemestersAsync();
            return Ok(semesters);
        }

        /// <summary>
        /// Get all courses
        /// </summary>
        [HttpGet("courses")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetAllCourses()
        {
            _logger.LogInformation("Getting all courses");
            var courses = await _enrollmentApiService.GetAllCoursesAsync();
            return Ok(courses);
        }

        /// <summary>
        /// Get printable course enrollment details for a student
        /// </summary>
        [HttpGet("print/{studentRegno}")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetPrintableCourseEnrollDetails(string studentRegno)
        {
            _logger.LogInformation("Getting printable enrollment details for student {StudentRegno}", studentRegno);
            
            if (string.IsNullOrWhiteSpace(studentRegno))
            {
                return BadRequest("Student registration number is required");
            }

            var details = await _enrollmentApiService.GetPrintableCourseEnrollDetailsAsync(studentRegno);
            
            if (details == null)
            {
                return NotFound("Enrollment details not found");
            }

            return Ok(details);
        }
    }

    public class CreateEnrollmentRequest
    {
        public string StudentRegno { get; set; } = string.Empty;
        public string Pincode { get; set; } = string.Empty;
        public int Session { get; set; }
        public int Department { get; set; }
        public int Level { get; set; }
        public int Course { get; set; }
        public int Semester { get; set; }
    }
}