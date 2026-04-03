using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AcademicReferenceApi.Domain.Entities;
using AcademicReferenceApi.Domain.Repositories;
using AcademicReferenceApi.Infrastructure.Data;

namespace AcademicReferenceApi.Infrastructure.Repositories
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
                .Include(ce => ce.Session)
                .Include(ce => ce.Department)
                .Include(ce => ce.Level)
                .Include(ce => ce.Semester)
                .FirstOrDefaultAsync(ce => ce.Id == id);
        }

        public async Task<IEnumerable<CourseEnroll>> GetAllAsync()
        {
            return await _context.CourseEnrolls
                .Include(ce => ce.Session)
                .Include(ce => ce.Department)
                .Include(ce => ce.Level)
                .Include(ce => ce.Semester)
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
            
            // Reload the entity with navigation properties
            await _context.Entry(courseEnroll)
                .Reference(ce => ce.Session)
                .LoadAsync();
            await _context.Entry(courseEnroll)
                .Reference(ce => ce.Department)
                .LoadAsync();
            await _context.Entry(courseEnroll)
                .Reference(ce => ce.Level)
                .LoadAsync();
            await _context.Entry(courseEnroll)
                .Reference(ce => ce.Semester)
                .LoadAsync();
            
            return courseEnroll;
        }

        public async Task<CourseEnroll> UpdateAsync(CourseEnroll courseEnroll)
        {
            if (courseEnroll == null)
            {
                throw new ArgumentNullException(nameof(courseEnroll));
            }

            var existingCourseEnroll = await _context.CourseEnrolls
                .FindAsync(courseEnroll.Id);

            if (existingCourseEnroll == null)
            {
                throw new InvalidOperationException($"CourseEnroll with ID {courseEnroll.Id} not found.");
            }

            _context.Entry(existingCourseEnroll).CurrentValues.SetValues(courseEnroll);
            await _context.SaveChangesAsync();
            
            // Reload the entity with navigation properties
            await _context.Entry(existingCourseEnroll)
                .Reference(ce => ce.Session)
                .LoadAsync();
            await _context.Entry(existingCourseEnroll)
                .Reference(ce => ce.Department)
                .LoadAsync();
            await _context.Entry(existingCourseEnroll)
                .Reference(ce => ce.Level)
                .LoadAsync();
            await _context.Entry(existingCourseEnroll)
                .Reference(ce => ce.Semester)
                .LoadAsync();
            
            return existingCourseEnroll;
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
    }
}