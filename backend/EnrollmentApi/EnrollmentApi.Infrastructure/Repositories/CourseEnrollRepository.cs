using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EnrollmentApi.Domain.Entities;
using EnrollmentApi.Domain.Repositories;
using EnrollmentApi.Infrastructure.Data;

namespace EnrollmentApi.Infrastructure.Repositories
{
    public class CourseEnrollRepository : ICourseEnrollRepository
    {
        private readonly ApplicationDbContext _context;

        public CourseEnrollRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<CourseEnroll?> GetByIdAsync(int id)
        {
            return await _context.CourseEnrolls
                .Include(ce => ce.Student)
                .Include(ce => ce.SessionNavigation)
                .Include(ce => ce.DepartmentNavigation)
                .Include(ce => ce.LevelNavigation)
                .Include(ce => ce.SemesterNavigation)
                .Include(ce => ce.CourseNavigation)
                .FirstOrDefaultAsync(ce => ce.Id == id);
        }

        public async Task<IEnumerable<CourseEnroll>> GetAllAsync()
        {
            return await _context.CourseEnrolls
                .Include(ce => ce.Student)
                .Include(ce => ce.SessionNavigation)
                .Include(ce => ce.DepartmentNavigation)
                .Include(ce => ce.LevelNavigation)
                .Include(ce => ce.SemesterNavigation)
                .Include(ce => ce.CourseNavigation)
                .ToListAsync();
        }

        public async Task<CourseEnroll> AddAsync(CourseEnroll courseEnroll)
        {
            if (courseEnroll == null)
            {
                throw new ArgumentNullException(nameof(courseEnroll));
            }

            await _context.CourseEnrolls.AddAsync(courseEnroll);
            await _context.SaveChangesAsync();
            return courseEnroll;
        }

        public async Task<CourseEnroll> UpdateAsync(CourseEnroll courseEnroll)
        {
            if (courseEnroll == null)
            {
                throw new ArgumentNullException(nameof(courseEnroll));
            }

            _context.CourseEnrolls.Update(courseEnroll);
            await _context.SaveChangesAsync();
            return courseEnroll;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var courseEnroll = await _context.CourseEnrolls.FindAsync(id);
            if (courseEnroll == null)
            {
                return false;
            }

            _context.CourseEnrolls.Remove(courseEnroll);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<CourseEnroll>> GetByStudentRegnoAsync(string studentRegno)
        {
            if (string.IsNullOrWhiteSpace(studentRegno))
            {
                throw new ArgumentException("Student registration number cannot be null or empty.", nameof(studentRegno));
            }

            return await _context.CourseEnrolls
                .Include(ce => ce.Student)
                .Include(ce => ce.SessionNavigation)
                .Include(ce => ce.DepartmentNavigation)
                .Include(ce => ce.LevelNavigation)
                .Include(ce => ce.SemesterNavigation)
                .Include(ce => ce.CourseNavigation)
                .Where(ce => ce.StudentRegno == studentRegno)
                .ToListAsync();
        }

        public async Task<IEnumerable<CourseEnroll>> GetBySessionAsync(int session)
        {
            return await _context.CourseEnrolls
                .Include(ce => ce.Student)
                .Include(ce => ce.SessionNavigation)
                .Include(ce => ce.DepartmentNavigation)
                .Include(ce => ce.LevelNavigation)
                .Include(ce => ce.SemesterNavigation)
                .Include(ce => ce.CourseNavigation)
                .Where(ce => ce.Session == session)
                .ToListAsync();
        }

        public async Task<IEnumerable<CourseEnroll>> GetByDepartmentAsync(int department)
        {
            return await _context.CourseEnrolls
                .Include(ce => ce.Student)
                .Include(ce => ce.SessionNavigation)
                .Include(ce => ce.DepartmentNavigation)
                .Include(ce => ce.LevelNavigation)
                .Include(ce => ce.SemesterNavigation)
                .Include(ce => ce.CourseNavigation)
                .Where(ce => ce.Department == department)
                .ToListAsync();
        }

        public async Task<IEnumerable<CourseEnroll>> GetByLevelAsync(int level)
        {
            return await _context.CourseEnrolls
                .Include(ce => ce.Student)
                .Include(ce => ce.SessionNavigation)
                .Include(ce => ce.DepartmentNavigation)
                .Include(ce => ce.LevelNavigation)
                .Include(ce => ce.SemesterNavigation)
                .Include(ce => ce.CourseNavigation)
                .Where(ce => ce.Level == level)
                .ToListAsync();
        }

        public async Task<IEnumerable<CourseEnroll>> GetBySemesterAsync(int semester)
        {
            return await _context.CourseEnrolls
                .Include(ce => ce.Student)
                .Include(ce => ce.SessionNavigation)
                .Include(ce => ce.DepartmentNavigation)
                .Include(ce => ce.LevelNavigation)
                .Include(ce => ce.SemesterNavigation)
                .Include(ce => ce.CourseNavigation)
                .Where(ce => ce.Semester == semester)
                .ToListAsync();
        }

        public async Task<IEnumerable<CourseEnroll>> GetByCourseAsync(int course)
        {
            return await _context.CourseEnrolls
                .Include(ce => ce.Student)
                .Include(ce => ce.SessionNavigation)
                .Include(ce => ce.DepartmentNavigation)
                .Include(ce => ce.LevelNavigation)
                .Include(ce => ce.SemesterNavigation)
                .Include(ce => ce.CourseNavigation)
                .Where(ce => ce.Course == course)
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(string studentRegno, int session, int department, int level, int semester, int course)
        {
            if (string.IsNullOrWhiteSpace(studentRegno))
            {
                throw new ArgumentException("Student registration number cannot be null or empty.", nameof(studentRegno));
            }

            return await _context.CourseEnrolls
                .AnyAsync(ce => ce.StudentRegno == studentRegno
                    && ce.Session == session
                    && ce.Department == department
                    && ce.Level == level
                    && ce.Semester == semester
                    && ce.Course == course);
        }

        public async Task<int> GetEnrollmentCountByCourseAsync(int course)
        {
            return await _context.CourseEnrolls
                .CountAsync(ce => ce.Course == course);
        }
    }
}