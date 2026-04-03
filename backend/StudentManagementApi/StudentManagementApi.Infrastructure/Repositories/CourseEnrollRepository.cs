using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StudentManagementApi.Domain.Entities;
using StudentManagementApi.Domain.Repositories;
using StudentManagementApi.Infrastructure.Data;

namespace StudentManagementApi.Infrastructure.Repositories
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

            courseEnroll.EnrollDate = DateTime.UtcNow;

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

            var existingCourseEnroll = await _context.CourseEnrolls
                .FirstOrDefaultAsync(ce => ce.Id == courseEnroll.Id);

            if (existingCourseEnroll == null)
            {
                throw new InvalidOperationException($"CourseEnroll with ID {courseEnroll.Id} not found.");
            }

            existingCourseEnroll.StudentRegno = courseEnroll.StudentRegno;
            existingCourseEnroll.Session = courseEnroll.Session;
            existingCourseEnroll.Department = courseEnroll.Department;
            existingCourseEnroll.Level = courseEnroll.Level;
            existingCourseEnroll.Semester = courseEnroll.Semester;
            existingCourseEnroll.Course = courseEnroll.Course;
            existingCourseEnroll.EnrollDate = courseEnroll.EnrollDate;

            _context.CourseEnrolls.Update(existingCourseEnroll);
            await _context.SaveChangesAsync();

            return existingCourseEnroll;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var courseEnroll = await _context.CourseEnrolls
                .FirstOrDefaultAsync(ce => ce.Id == id);

            if (courseEnroll == null)
            {
                return false;
            }

            _context.CourseEnrolls.Remove(courseEnroll);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}