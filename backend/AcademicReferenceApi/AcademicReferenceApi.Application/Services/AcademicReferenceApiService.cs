using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using AcademicReferenceApi.Application.Interfaces;
using AcademicReferenceApi.Domain.Entities;
using AcademicReferenceApi.Infrastructure.Data;

namespace AcademicReferenceApi.Application.Services
{
    public class AcademicReferenceApiService : IAcademicReferenceApiService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AcademicReferenceApiService> _logger;

        public AcademicReferenceApiService(
            ApplicationDbContext context,
            ILogger<AcademicReferenceApiService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Department> CreateDepartmentAsync(string departmentName)
        {
            if (string.IsNullOrWhiteSpace(departmentName))
            {
                throw new ArgumentException("Department name cannot be null or empty.", nameof(departmentName));
            }

            var department = new Department
            {
                DepartmentName = departmentName,
                CreationDate = DateTime.UtcNow
            };

            await _context.Departments.AddAsync(department);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Department created with ID {DepartmentId}", department.Id);
            return department;
        }

        public async Task<bool> DeleteDepartmentAsync(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                _logger.LogWarning("Department with ID {DepartmentId} not found for deletion.", id);
                return false;
            }

            var hasDependentEnrolls = await _context.CourseEnrolls
                .AnyAsync(ce => ce.DepartmentId == id);

            if (hasDependentEnrolls)
            {
                _logger.LogWarning("Cannot delete Department with ID {DepartmentId} because dependent CourseEnrolls exist.", id);
                return false;
            }

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Department with ID {DepartmentId} deleted successfully.", id);
            return true;
        }

        public async Task<IEnumerable<Department>> GetAllDepartmentsAsync()
        {
            var departments = await _context.Departments
                .OrderBy(d => d.DepartmentName)
                .ToListAsync();

            _logger.LogInformation("Retrieved {Count} departments.", departments.Count);
            return departments;
        }

        public async Task<Level> CreateLevelAsync(string levelName)
        {
            if (string.IsNullOrWhiteSpace(levelName))
            {
                throw new ArgumentException("Level name cannot be null or empty.", nameof(levelName));
            }

            var level = new Level
            {
                LevelName = levelName,
                CreationDate = DateTime.UtcNow
            };

            await _context.Levels.AddAsync(level);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Level created with ID {LevelId}", level.Id);
            return level;
        }

        public async Task<bool> DeleteLevelAsync(int id)
        {
            var level = await _context.Levels.FindAsync(id);
            if (level == null)
            {
                _logger.LogWarning("Level with ID {LevelId} not found for deletion.", id);
                return false;
            }

            var hasDependentEnrolls = await _context.CourseEnrolls
                .AnyAsync(ce => ce.LevelId == id);

            if (hasDependentEnrolls)
            {
                _logger.LogWarning("Cannot delete Level with ID {LevelId} because dependent CourseEnrolls exist.", id);
                return false;
            }

            _context.Levels.Remove(level);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Level with ID {LevelId} deleted successfully.", id);
            return true;
        }

        public async Task<IEnumerable<Level>> GetAllLevelsAsync()
        {
            try
            {
                _logger.LogInformation("Retrieving all levels");
                var levels = await _context.Levels
                    .OrderBy(l => l.LevelName)
                    .ToListAsync();
                return levels;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all levels");
                throw;
            }
        }

        public async Task<Semester> CreateSemesterAsync(string semesterName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(semesterName))
                {
                    throw new ArgumentException("Semester name cannot be empty", nameof(semesterName));
                }

                _logger.LogInformation("Creating new semester: {SemesterName}", semesterName);
                
                var semester = new Semester
                {
                    SemesterName = semesterName,
                    CreationDate = DateTime.UtcNow
                };

                await _context.Semesters.AddAsync(semester);
                await _context.SaveChangesAsync();

                return semester;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating semester: {SemesterName}", semesterName);
                throw;
            }
        }

        public async Task<bool> DeleteSemesterAsync(int id)
        {
            try
            {
                _logger.LogInformation("Attempting to delete semester with ID: {Id}", id);
                
                var semester = await _context.Semesters.FindAsync(id);
                if (semester == null)
                {
                    _logger.LogWarning("Semester with ID {Id} not found", id);
                    return false;
                }

                // Check for dependent records in courseenrolls
                var hasDependentEnrolls = await _context.CourseEnrolls
                    .AnyAsync(ce => ce.SemesterId == id);
                
                if (hasDependentEnrolls)
                {
                    _logger.LogWarning("Cannot delete semester {Id}: dependent course enrollments exist", id);
                    return false;
                }

                _context.Semesters.Remove(semester);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting semester with ID: {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<Semester>> GetAllSemestersAsync()
        {
            try
            {
                _logger.LogInformation("Retrieving all semesters");
                var semesters = await _context.Semesters
                    .OrderBy(s => s.SemesterName)
                    .ToListAsync();
                return semesters;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all semesters");
                throw;
            }
        }

        public async Task<Session> CreateSessionAsync(string sessionName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sessionName))
                {
                    throw new ArgumentException("Session name cannot be empty", nameof(sessionName));
                }

                _logger.LogInformation("Creating new session: {SessionName}", sessionName);
                
                var session = new Session
                {
                    SessionName = sessionName,
                    CreationDate = DateTime.UtcNow
                };

                await _context.Sessions.AddAsync(session);
                await _context.SaveChangesAsync();

                return session;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating session: {SessionName}", sessionName);
                throw;
            }
        }

        public async Task<bool> DeleteSessionAsync(int id)
        {
            try
            {
                _logger.LogInformation("Attempting to delete session with ID: {SessionId}", id);

                // Check for dependent records in courseenrolls table
                var hasDependentEnrolls = await _context.CourseEnrolls
                    .AnyAsync(ce => ce.SessionId == id);

                if (hasDependentEnrolls)
                {
                    _logger.LogWarning("Cannot delete session with ID {SessionId} - dependent course enrollments exist", id);
                    return false;
                }

                var session = await _context.Sessions.FindAsync(id);
                if (session == null)
                {
                    _logger.LogWarning("Session with ID {SessionId} not found", id);
                    return false;
                }

                _context.Sessions.Remove(session);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Successfully deleted session with ID: {SessionId}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting session with ID: {SessionId}", id);
                throw;
            }
        }

        public async Task<IEnumerable<Session>> GetAllSessionsAsync()
        {
            try
            {
                _logger.LogInformation("Retrieving all sessions");

                var sessions = await _context.Sessions
                    .OrderByDescending(s => s.CreationDate)
                    .ToListAsync();

                _logger.LogInformation("Retrieved {Count} sessions", sessions.Count);
                return sessions;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all sessions");
                throw;
            }
        }
    }
}
