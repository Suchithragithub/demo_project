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
    public class SemesterRepository : ISemesterRepository
    {
        private readonly ApplicationDbContext _context;

        public SemesterRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<Semester?> GetByIdAsync(int id)
        {
            return await _context.Semesters
                .Include(s => s.CourseEnrolls)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<Semester>> GetAllAsync()
        {
            return await _context.Semesters
                .Include(s => s.CourseEnrolls)
                .ToListAsync();
        }

        public async Task<Semester> AddAsync(Semester semester)
        {
            if (semester == null)
            {
                throw new ArgumentNullException(nameof(semester));
            }

            if (semester.CreationDate == null || semester.CreationDate == DateTime.MinValue)
            {
                semester.CreationDate = DateTime.UtcNow;
            }

            await _context.Semesters.AddAsync(semester);
            await _context.SaveChangesAsync();
            return semester;
        }

        public async Task<Semester> UpdateAsync(Semester semester)
        {
            if (semester == null)
            {
                throw new ArgumentNullException(nameof(semester));
            }

            var existingSemester = await _context.Semesters.FindAsync(semester.Id);
            if (existingSemester == null)
            {
                throw new InvalidOperationException($"Semester with ID {semester.Id} not found.");
            }

            existingSemester.SemesterName = semester.SemesterName;
            existingSemester.UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

            _context.Semesters.Update(existingSemester);
            await _context.SaveChangesAsync();
            return existingSemester;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var semester = await _context.Semesters.FindAsync(id);
            if (semester == null)
            {
                return false;
            }

            _context.Semesters.Remove(semester);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
