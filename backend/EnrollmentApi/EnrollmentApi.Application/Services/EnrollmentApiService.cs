using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using EnrollmentApi.Application.Models;
using EnrollmentApi.Application.Interfaces;
using EnrollmentApi.Domain.Entities;
using EnrollmentApi.Infrastructure.Data;

namespace EnrollmentApi.Application.Services
{
    public class EnrollmentApiService : IEnrollmentApiService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<EnrollmentApiService> _logger;

        public EnrollmentApiService(
            ApplicationDbContext context,
            ILogger<EnrollmentApiService> logger)
        {
            _context = context;
            _logger = logger;
        }

       public async Task<IEnumerable<EnrollmentHistoryDto>> GetEnrollmentHistoryAsync()
        {
            var enrollments = await _context.CourseEnrolls
                .Include(ce => ce.CourseNavigation)
                .Include(ce => ce.SessionNavigation)
                .Include(ce => ce.DepartmentNavigation)
                .Include(ce => ce.SemesterNavigation)
                .Include(ce => ce.Student)
                .AsNoTracking()
                .ToListAsync();

            return enrollments.Select(ce => new EnrollmentHistoryDto
            {
                CourseId = ce.Course ?? 0,
                CourseName = "N/A",                    // Placeholder - entity has no Name
                Session = "N/A",
                Department = "N/A",
                EnrollDate = ce.EnrollDate,
                Semester = "N/A",
                StudentName = "N/A",
                StudentRegno = ce.StudentRegno ?? string.Empty
            }).ToList();
        }

        public async Task<IEnumerable<PrintableEnrollmentDto>> GetPrintableEnrollmentsByCourseAsync(int courseId)
        {
            var enrollments = await _context.CourseEnrolls
                .Include(ce => ce.CourseNavigation)
                .Include(ce => ce.SessionNavigation)
                .Include(ce => ce.DepartmentNavigation)
                .Include(ce => ce.LevelNavigation)
                .Include(ce => ce.SemesterNavigation)
                .Include(ce => ce.Student)
                .Where(ce => ce.Course == courseId)
                .AsNoTracking()
                .ToListAsync();

            return enrollments.Select(ce => new PrintableEnrollmentDto
            {
                CourseName = "N/A",
                CourseCode = "N/A",
                CourseUnit = 0,
                Session = "N/A",
                Department = "N/A",
                Level = "N/A",
                EnrollDate = ce.EnrollDate,
                Semester = "N/A",
                StudentName = "N/A",
                StudentPhoto = null,
                StudentCgpa = 0,
                StudentRegno = ce.StudentRegno ?? string.Empty,
                StudentRegistrationDate = null
            }).ToList();
        }

        public async Task<bool> CheckStudentEnrollmentExistsAsync(int courseId, string studentRegno)
        {
            if (string.IsNullOrWhiteSpace(studentRegno)) return false;

            return await _context.CourseEnrolls
                .AnyAsync(ce => ce.Course == courseId && ce.StudentRegno == studentRegno);
        }

        public async Task<int> GetCourseEnrollmentCountAsync(int courseId)
        {
            return await _context.CourseEnrolls
                .CountAsync(ce => ce.Course == courseId);
        }

       public async Task<int?> GetCourseSeatLimitAsync(int courseId)
        {
            var course = await _context.Courses.FindAsync(courseId);
            return course?.Id > 0 ? 100 : null;   // Placeholder - entity has no NoofSeats
        }

       public async Task<IEnumerable<CourseEnrollDetailsDto>> GetEnrollmentHistoryByStudentAsync(string studentRegno)
        {
            if (string.IsNullOrWhiteSpace(studentRegno))
                throw new ArgumentException("Student registration number cannot be null or empty.", nameof(studentRegno));

            var enrollments = await _context.CourseEnrolls
                .Include(ce => ce.CourseNavigation)
                .Include(ce => ce.SessionNavigation)
                .Include(ce => ce.DepartmentNavigation)
                .Include(ce => ce.LevelNavigation)
                .Include(ce => ce.SemesterNavigation)
                .Where(ce => ce.StudentRegno == studentRegno)
                .ToListAsync();

            return enrollments.Select(ce => new CourseEnrollDetailsDto
            {
                CourseId = ce.Course ?? 0,
                CourseName = "N/A",
                Session = "N/A",
                Department = "N/A",
                Level = "N/A",
                Semester = "N/A",
                EnrollDate = ce.EnrollDate
            }).ToList();
        }

        public async Task<CourseEnroll> CreateEnrollmentAsync(string studentRegno, string pincode, int session, int department, int level, int course, int semester)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        throw new ArgumentException("Student registration number cannot be null or empty.", nameof(studentRegno));
    }

    if (string.IsNullOrWhiteSpace(pincode))
    {
        throw new ArgumentException("Pincode cannot be null or empty.", nameof(pincode));
    }

    var existingEnrollment = await _context.CourseEnrolls
        .AnyAsync(ce => ce.StudentRegno == studentRegno
            && ce.Session == session
            && ce.Department == department
            && ce.Level == level
            && ce.Course == course
            && ce.Semester == semester);

    if (existingEnrollment)
    {
        throw new InvalidOperationException("Student is already enrolled in this course for the specified session, department, level, and semester.");
    }

    var courseEnroll = new CourseEnroll
    {
        StudentRegno = studentRegno,
        Pincode = pincode,
        Session = session,
        Department = department,
        Level = level,
        Course = course,
        Semester = semester,
        EnrollDate = DateTime.UtcNow
    };

    await _context.CourseEnrolls.AddAsync(courseEnroll);
    await _context.SaveChangesAsync();

    return courseEnroll;
}

        public async Task<Student?> GetStudentByRegnoAsync(string studentRegno)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        return null;
    }

    return await _context.Students
        .AsNoTracking()
        .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno);
}

        public async Task<IEnumerable<Session>> GetAllSessionsAsync()
{
    return await _context.Sessions
        .AsNoTracking()
        .ToListAsync();
}

        public async Task<IEnumerable<Department>> GetAllDepartmentsAsync()
{
    return await _context.Departments
        .AsNoTracking()
        .ToListAsync();
}

        public async Task<IEnumerable<Level>> GetAllLevelsAsync()
{
    _logger.LogInformation("Retrieving all levels for enrollment");
    return await _context.Levels
        .AsNoTracking()
        .ToListAsync();
}

        public async Task<IEnumerable<Semester>> GetAllSemestersAsync()
{
    _logger.LogInformation("Retrieving all semesters for enrollment");
    return await _context.Semesters
        .AsNoTracking()
        .ToListAsync();
}

        public async Task<IEnumerable<Course>> GetAllCoursesAsync()
{
    _logger.LogInformation("Retrieving all courses for enrollment");
    return await _context.Courses
        .AsNoTracking()
        .ToListAsync();
}

        public async Task<CourseEnrollDetailsDto?> GetPrintableCourseEnrollDetailsAsync(string studentRegno)
        {
            if (string.IsNullOrWhiteSpace(studentRegno))
            {
                _logger.LogWarning("GetPrintableCourseEnrollDetailsAsync called with null or empty studentRegno");
                return null;
            }

            _logger.LogInformation("Retrieving printable course enrollment details for student: {StudentRegno}", studentRegno);

            var enrollments = await _context.CourseEnrolls
                .Include(ce => ce.CourseNavigation)
                .Include(ce => ce.SessionNavigation)
                .Include(ce => ce.DepartmentNavigation)
                .Include(ce => ce.LevelNavigation)
                .Include(ce => ce.SemesterNavigation)
                .Include(ce => ce.Student)
                .Where(ce => ce.StudentRegno == studentRegno)
                .ToListAsync();

            if (!enrollments.Any())
            {
                _logger.LogWarning("No enrollment records found for student: {StudentRegno}", studentRegno);
                return null;
            }

            var firstEnrollment = enrollments.First();
            var student = firstEnrollment.Student;

            if (student == null)
            {
                _logger.LogWarning("Student record not found for studentRegno: {StudentRegno}", studentRegno);
                return null;
            }

            var courseDetails = enrollments.Select(ce => new CourseEnrollCourseDto
            {
                CourseName = ce.CourseNavigation?.CourseName,
                CourseCode = ce.CourseNavigation?.CourseCode,
                CourseUnit = ce.CourseNavigation?.CourseUnit,
                EnrollDate = ce.EnrollDate
            }).ToList();

            var result = new CourseEnrollDetailsDto
            {
                StudentName = student.Name,
                StudentPhoto = student.Photo,
                Cgpa = student.Cgpa,
                StudentRegDate = student.CreationDate,

                Session = firstEnrollment.SessionNavigation?.Name,

                // TEMP FIX (until you update entities)
                Department = null,
                Level = null,
                Semester = null,

                Courses = courseDetails
            };

            return result;
        }
    }
}