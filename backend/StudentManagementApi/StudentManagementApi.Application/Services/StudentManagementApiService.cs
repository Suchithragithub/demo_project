using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentManagementApi.Application.Interfaces;
using StudentManagementApi.Domain.Entities;
using StudentManagementApi.Infrastructure.Data;

namespace StudentManagementApi.Application.Services
{
    public class StudentManagementApiService : IStudentManagementApiService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StudentManagementApiService> _logger;

        public StudentManagementApiService(
            ApplicationDbContext context,
            ILogger<StudentManagementApiService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<bool> CheckStudentRegistrationAvailabilityAsync(string regno)
        {
            if (string.IsNullOrWhiteSpace(regno)) return false;

            var student = await _context.Students
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StudentRegno == regno);

            return student != null;
        }

        // Single implementation with nullable photo/cgpa — satisfies the interface
        public async Task<bool> UpdateStudentProfileAsync(string studentRegno, string studentName, string? photo, decimal? cgpa)
        {
            if (string.IsNullOrWhiteSpace(studentRegno)) return false;

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno);

            if (student == null) return false;

            student.StudentName = studentName;
            if (!string.IsNullOrWhiteSpace(photo))
                student.StudentPhoto = photo;
            student.Cgpa = cgpa;
            student.UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

            _context.Students.Update(student);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Student profile updated for {RegNo}", studentRegno);
            return true;
        }

        // Single implementation — removed the duplicate at line 331
        public async Task<Student?> GetStudentByRegnoAsync(string regid)
        {
            if (string.IsNullOrWhiteSpace(regid)) return null;

            return await _context.Students
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.StudentRegno == regid);
        }

        public async Task<bool> DeleteStudentAsync(string studentRegno)
        {
            if (string.IsNullOrWhiteSpace(studentRegno)) return false;

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno);

            if (student == null) return false;

            var hasDependentEnrollments = await _context.CourseEnrolls
                .AnyAsync(ce => ce.StudentRegno == studentRegno);

            if (hasDependentEnrollments)
            {
                _logger.LogWarning("Cannot delete student {RegNo} — dependent enrollments exist", studentRegno);
                return false;
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ResetStudentPasswordAsync(string studentRegno, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(studentRegno) || string.IsNullOrWhiteSpace(newPassword)) return false;

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno);

            if (student == null) return false;

            student.Password = newPassword;
            student.UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

            _context.Students.Update(student);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            return await _context.Students
                .AsNoTracking()
                .OrderBy(s => s.StudentRegno)
                .ToListAsync();
        }

        public async Task<Student> CreateStudentAsync(string studentName, string studentRegno, string password, string pincode)
        {
            if (string.IsNullOrWhiteSpace(studentName))
                throw new ArgumentException("Student name cannot be empty.", nameof(studentName));
            if (string.IsNullOrWhiteSpace(studentRegno))
                throw new ArgumentException("Registration number cannot be empty.", nameof(studentRegno));
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty.", nameof(password));
            if (string.IsNullOrWhiteSpace(pincode))
                throw new ArgumentException("Pincode cannot be empty.", nameof(pincode));

            var existing = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno);

            if (existing != null)
                throw new InvalidOperationException($"Student '{studentRegno}' already exists.");

            var student = new Student
            {
                StudentName = studentName,
                StudentRegno = studentRegno,
                Password = password,
                Pincode = pincode,
                Creationdate = DateTime.UtcNow
            };

            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<IEnumerable<UserLog>> GetAllUserLogsAsync()
        {
            return await _context.UserLogs
                .AsNoTracking()
                .OrderByDescending(ul => ul.LoginTime)
                .ToListAsync();
        }

        public async Task<Student?> GetStudentByPasswordAsync(string password)
        {
            if (string.IsNullOrWhiteSpace(password)) return null;

            return await _context.Students
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Password == password);
        }

        public async Task<bool> UpdateStudentPasswordAsync(string studentRegno, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(studentRegno))
                throw new ArgumentException("Registration number cannot be empty.", nameof(studentRegno));
            if (string.IsNullOrWhiteSpace(newPassword))
                throw new ArgumentException("New password cannot be empty.", nameof(newPassword));

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno);

            if (student == null) return false;

            student.Password = newPassword;
            student.UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

            _context.Students.Update(student);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Student?> AuthenticateStudentAsync(string regno, string password)
        {
            if (string.IsNullOrWhiteSpace(regno) || string.IsNullOrWhiteSpace(password)) return null;

            return await _context.Students
                .FirstOrDefaultAsync(s => s.StudentRegno == regno && s.Password == password);
        }

        public async Task<UserLog> CreateUserLogAsync(string studentRegno, string userIp, int status)
        {
            if (string.IsNullOrWhiteSpace(studentRegno))
                throw new ArgumentException("Registration number cannot be empty.", nameof(studentRegno));

            var userLog = new UserLog
            {
                StudentRegno = studentRegno,
                UserIp = System.Text.Encoding.UTF8.GetBytes(userIp ?? string.Empty),
                Status = status,
                LoginTime = DateTime.UtcNow
            };

            await _context.UserLogs.AddAsync(userLog);
            await _context.SaveChangesAsync();
            return userLog;
        }

        public async Task<bool> UpdateUserLogLogoutAsync(string studentRegno, DateTime logoutDate)
        {
            if (string.IsNullOrWhiteSpace(studentRegno)) return false;

            var userLog = await _context.UserLogs
                .Where(ul => ul.StudentRegno == studentRegno && ul.Logout == null)
                .OrderByDescending(ul => ul.LoginTime)
                .FirstOrDefaultAsync();

            if (userLog == null) return false;

            userLog.Logout = logoutDate.ToString("yyyy-MM-dd HH:mm:ss");
            _context.UserLogs.Update(userLog); // was _context.Students.Update(student) — wrong type entirely
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Student>> GetStudentsByPincodeAsync(string pincode)
        {
            if (string.IsNullOrWhiteSpace(pincode)) return Enumerable.Empty<Student>();

            return await _context.Students
                .Where(s => s.Pincode == pincode)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}