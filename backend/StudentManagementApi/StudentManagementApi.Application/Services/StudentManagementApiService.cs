using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentManagementApi.Application.Models;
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
    if (string.IsNullOrWhiteSpace(regno))
    {
        return false;
    }

    var student = await _context.Students
        .AsNoTracking()
        .FirstOrDefaultAsync(s => s.StudentRegno == regno);

    return student != null;
}

        public async Task<bool> UpdateStudentProfileAsync(string regid, string studentname, string photo, decimal cgpa)
{
    if (string.IsNullOrWhiteSpace(regid))
    {
        _logger.LogWarning("UpdateStudentProfileAsync called with null or empty regid");
        return false;
    }

    var student = await _context.Students
        .FirstOrDefaultAsync(s => s.StudentRegno == regid);

    if (student == null)
    {
        _logger.LogWarning("Student with registration number {RegNo} not found", regid);
        return false;
    }

    student.StudentName = studentname;
    student.StudentPhoto = photo;
    student.Cgpa = cgpa;
    student.UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

    _context.Students.Update(student);
    await _context.SaveChangesAsync();

    _logger.LogInformation("Student profile updated for {RegNo}", regid);
    return true;
}

        public async Task<Student?> GetStudentByRegnoAsync(string regid)
{
    if (string.IsNullOrWhiteSpace(regid))
    {
        return null;
    }

    return await _context.Students
        .AsNoTracking()
        .FirstOrDefaultAsync(s => s.StudentRegno == regid);
}

        public async Task<bool> DeleteStudentAsync(string studentRegno)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        _logger.LogWarning("DeleteStudentAsync called with null or empty studentRegno");
        return false;
    }

    var student = await _context.Students
        .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno);

    if (student == null)
    {
        _logger.LogWarning("Student with registration number {RegNo} not found for deletion", studentRegno);
        return false;
    }

    var hasDependentEnrollments = await _context.CourseEnrolls
        .AnyAsync(ce => ce.StudentRegno == studentRegno);

    if (hasDependentEnrollments)
    {
        _logger.LogWarning("Cannot delete student {RegNo} - dependent course enrollments exist", studentRegno);
        return false;
    }

    _context.Students.Remove(student);
    await _context.SaveChangesAsync();

    _logger.LogInformation("Student {RegNo} deleted successfully", studentRegno);
    return true;
}

        public async Task<bool> ResetStudentPasswordAsync(string studentRegno, string newPassword)
{
    if (string.IsNullOrWhiteSpace(studentRegno) || string.IsNullOrWhiteSpace(newPassword))
    {
        _logger.LogWarning("ResetStudentPasswordAsync called with invalid parameters");
        return false;
    }

    var student = await _context.Students
        .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno);

    if (student == null)
    {
        _logger.LogWarning("Student with registration number {RegNo} not found for password reset", studentRegno);
        return false;
    }

    student.Password = newPassword;
    student.UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

    _context.Students.Update(student);
    await _context.SaveChangesAsync();

    _logger.LogInformation("Password reset successfully for student {RegNo}", studentRegno);
    return true;
}

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
{
    _logger.LogInformation("Retrieving all students");
    return await _context.Students
        .AsNoTracking()
        .OrderBy(s => s.StudentRegno)
        .ToListAsync();
}

        public async Task<Student> CreateStudentAsync(string studentName, string studentRegno, string password, string pincode)
{
    if (string.IsNullOrWhiteSpace(studentName))
    {
        throw new ArgumentException("Student name cannot be null or empty.", nameof(studentName));
    }
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        throw new ArgumentException("Student registration number cannot be null or empty.", nameof(studentRegno));
    }
    if (string.IsNullOrWhiteSpace(password))
    {
        throw new ArgumentException("Password cannot be null or empty.", nameof(password));
    }
    if (string.IsNullOrWhiteSpace(pincode))
    {
        throw new ArgumentException("Pincode cannot be null or empty.", nameof(pincode));
    }

    var existingStudent = await _context.Students
        .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno);
    
    if (existingStudent != null)
    {
        throw new InvalidOperationException($"Student with registration number '{studentRegno}' already exists.");
    }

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

    _logger.LogInformation("Student created with registration number: {StudentRegno}", studentRegno);
    return student;
}

        public async Task<IEnumerable<UserLog>> GetAllUserLogsAsync()
{
    _logger.LogInformation("Retrieving all user logs");
    return await _context.UserLogs
        .AsNoTracking()
        .OrderByDescending(ul => ul.LoginTime)
        .ToListAsync();
}

        public async Task<Student?> GetStudentByPasswordAsync(string password)
{
    if (string.IsNullOrWhiteSpace(password))
    {
        return null;
    }

    _logger.LogInformation("Retrieving student by password");
    return await _context.Students
        .AsNoTracking()
        .FirstOrDefaultAsync(s => s.Password == password);
}

        public async Task<bool> UpdateStudentPasswordAsync(string studentRegno, string newPassword)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        throw new ArgumentException("Student registration number cannot be null or empty.", nameof(studentRegno));
    }
    if (string.IsNullOrWhiteSpace(newPassword))
    {
        throw new ArgumentException("New password cannot be null or empty.", nameof(newPassword));
    }

    var student = await _context.Students
        .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno);

    if (student == null)
    {
        _logger.LogWarning("Student with registration number {StudentRegno} not found for password update", studentRegno);
        return false;
    }

    student.Password = newPassword;
    student.UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

    _context.Students.Update(student);
    await _context.SaveChangesAsync();

    _logger.LogInformation("Password updated for student: {StudentRegno}", studentRegno);
    return true;
}

        public async Task<Student?> AuthenticateStudentAsync(string regno, string password)
{
    if (string.IsNullOrWhiteSpace(regno) || string.IsNullOrWhiteSpace(password))
    {
        return null;
    }

    return await _context.Students
        .FirstOrDefaultAsync(s => s.StudentRegno == regno && s.Password == password);
}

        public async Task<UserLog> CreateUserLogAsync(string studentRegno, string userIp, int status)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        throw new ArgumentException("Student registration number cannot be null or empty.", nameof(studentRegno));
    }

    var userLog = new UserLog
    {
        StudentRegno = studentRegno,
        Userip = System.Text.Encoding.UTF8.GetBytes(userIp ?? string.Empty),
        Status = status,
        LoginTime = DateTime.UtcNow
    };

    await _context.UserLogs.AddAsync(userLog);
    await _context.SaveChangesAsync();

    return userLog;
}

        public async Task<bool> UpdateUserLogLogoutAsync(string studentRegno, DateTime logoutDate)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        return false;
    }

    var userLog = await _context.UserLogs
        .Where(ul => ul.StudentRegno == studentRegno && ul.Logout == null)
        .OrderByDescending(ul => ul.LoginTime)
        .FirstOrDefaultAsync();

    if (userLog == null)
    {
        return false;
    }

    userLog.Logout = logoutDate.ToString("yyyy-MM-dd HH:mm:ss");
    _context.UserLogs.Update(userLog);
    await _context.SaveChangesAsync();

    return true;
}

        public async Task<bool> UpdateStudentProfileAsync(string studentRegno, string studentName, string? photo, decimal? cgpa)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        return false;
    }

    var student = await _context.Students
        .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno);

    if (student == null)
    {
        return false;
    }

    student.StudentName = studentName;
    if (!string.IsNullOrWhiteSpace(photo))
    {
        student.StudentPhoto = photo;
    }
    student.Cgpa = cgpa;
    student.UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

    _context.Students.Update(student);
    await _context.SaveChangesAsync();

    return true;
}

        public async Task<Student?> GetStudentByRegnoAsync(string studentRegno)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        return null;
    }

    return await _context.Students
        .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno);
}

        public async Task<IEnumerable<Student>> GetStudentsByPincodeAsync(string pincode)
{
    if (string.IsNullOrWhiteSpace(pincode))
    {
        _logger.LogWarning("GetStudentsByPincodeAsync called with null or empty pincode");
        return Enumerable.Empty<Student>();
    }

    try
    {
        var students = await _context.Students
            .Where(s => s.Pincode == pincode)
            .AsNoTracking()
            .ToListAsync();

        _logger.LogInformation("Retrieved {Count} students with pincode {Pincode}", students.Count, pincode);
        return students;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error retrieving students by pincode {Pincode}", pincode);
        throw;
    }
}
    }
}
