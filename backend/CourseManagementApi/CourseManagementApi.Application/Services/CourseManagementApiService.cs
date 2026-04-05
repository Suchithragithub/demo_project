using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using CourseManagementApi.Application.DTOs.Admin;
using CourseManagementApi.Application.Interfaces;
using CourseManagementApi.Domain.Entities;
using CourseManagementApi.Infrastructure.Data;

namespace CourseManagementApi.Application.Services
{
    public class CourseManagementApiService : ICourseManagementApiService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CourseManagementApiService> _logger;

        public CourseManagementApiService(
            ApplicationDbContext context,
            ILogger<CourseManagementApiService> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<CreateCourseResponseDto> CreateCourseAsync(CreateCourseDto request)
        {
            try
            {
                _logger.LogInformation("Creating new course with code: {CourseCode}", request.CourseCode);

                var course = new Course
                {
                    CourseCode = request.CourseCode,
                    CourseName = request.CourseName,
                    CourseUnit = request.CourseUnit,
                    NoofSeats = request.NoofSeats,
                    CreationDate = DateTime.UtcNow
                };

                await _context.Courses.AddAsync(course);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Course created successfully with ID: {CourseId}", course.Id);

                return new CreateCourseResponseDto
                {
                    Success = true,
                    Message = "Course created successfully",
                    CourseId = course.Id
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating course with code: {CourseCode}", request.CourseCode);
                return new CreateCourseResponseDto
                {
                    Success = false,
                    Message = $"Error creating course: {ex.Message}"
                };
            }
        }

        public async Task<DeleteCourseResponseDto> DeleteCourseAsync(int courseId)
        {
            try
            {
                _logger.LogInformation("Attempting to delete course with ID: {CourseId}", courseId);

                // Check for dependent enrollments using CourseId (assuming the FK is CourseId)
                var hasDependentEnrollments = await _context.Set<CourseEnroll>()
                    .AsNoTracking()
                    .AnyAsync(ce => ce.CourseId == courseId);   // Fixed: Use CourseId instead of ce.Course == string

                if (hasDependentEnrollments)
                {
                    _logger.LogWarning("Cannot delete course {CourseId} - dependent enrollments exist", courseId);
                    return new DeleteCourseResponseDto
                    {
                        Success = false,
                        Message = "Cannot delete course. There are existing enrollments for this course."
                    };
                }

                var course = await _context.Courses.FindAsync(courseId);
                if (course == null)
                {
                    _logger.LogWarning("Course with ID {CourseId} not found", courseId);
                    return new DeleteCourseResponseDto
                    {
                        Success = false,
                        Message = "Course not found"
                    };
                }

                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Course {CourseId} deleted successfully", courseId);

                return new DeleteCourseResponseDto
                {
                    Success = true,
                    Message = "Course deleted successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting course with ID: {CourseId}", courseId);
                return new DeleteCourseResponseDto
                {
                    Success = false,
                    Message = $"Error deleting course: {ex.Message}"
                };
            }
        }

        public async Task<IEnumerable<CourseListDto>> GetAllCoursesAsync()
        {
            try
            {
                _logger.LogInformation("Retrieving all courses");

                var courses = await _context.Courses
                    .AsNoTracking()
                    .OrderBy(c => c.Id)
                    .Select(c => new CourseListDto
                    {
                        Id = c.Id,
                        CourseCode = c.CourseCode,
                        CourseName = c.CourseName,
                        CourseUnit = c.CourseUnit,
                        NoofSeats = c.NoofSeats,
                        CreationDate = c.CreationDate,
                        UpdationDate = c.UpdationDate
                    })
                    .ToListAsync();

                _logger.LogInformation("Retrieved {Count} courses", courses.Count);

                return courses;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all courses");
                return new List<CourseListDto>();
            }
        }

        public async Task<UpdateCourseResponseDto> UpdateCourseAsync(int id, UpdateCourseDto request)
        {
            try
            {
                _logger.LogInformation("Updating course with ID: {CourseId}", id);

                var course = await _context.Courses.FindAsync(id);
                if (course == null)
                {
                    _logger.LogWarning("Course with ID {CourseId} not found", id);
                    return new UpdateCourseResponseDto
                    {
                        Success = false,
                        Message = "Course not found"
                    };
                }

                course.CourseCode = request.CourseCode;
                course.CourseName = request.CourseName;
                course.CourseUnit = request.CourseUnit;
                course.NoofSeats = request.NoofSeats;
                course.UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

                _context.Courses.Update(course);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Course {CourseId} updated successfully", id);

                return new UpdateCourseResponseDto
                {
                    Success = true,
                    Message = "Course updated successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating course with ID: {CourseId}", id);
                return new UpdateCourseResponseDto
                {
                    Success = false,
                    Message = $"Error updating course: {ex.Message}"
                };
            }
        }

        public async Task<CourseDetailDto?> GetCourseByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Retrieving course with ID: {CourseId}", id);

                var course = await _context.Courses
                    .AsNoTracking()
                    .Where(c => c.Id == id)
                    .Select(c => new CourseDetailDto
                    {
                        Id = c.Id,
                        CourseCode = c.CourseCode,
                        CourseName = c.CourseName,
                        CourseUnit = c.CourseUnit,
                        NoofSeats = c.NoofSeats,
                        CreationDate = c.CreationDate,
                        UpdationDate = c.UpdationDate
                    })
                    .FirstOrDefaultAsync();

                if (course == null)
                {
                    _logger.LogWarning("Course with ID {CourseId} not found", id);
                }

                return course;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving course with ID: {CourseId}", id);
                return null;
            }
        }
    }
}