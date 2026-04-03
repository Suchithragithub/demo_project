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
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<IEnumerable<Semester>> GetAllAsync()
        {
            return await _context.Semesters
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Semester> AddAsync(Semester semester)
        {
            if (semester == null)
            {
                throw new ArgumentNullException(nameof(semester));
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

            var existingSemester = await _context.Semesters
                .FirstOrDefaultAsync(s => s.Id == semester.Id);

            if (existingSemester == null)
            {
                throw new InvalidOperationException($"Semester with ID {semester.Id} not found.");
            }

            _context.Entry(existingSemester).CurrentValues.SetValues(semester);
            await _context.SaveChangesAsync();
            return existingSemester;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var semester = await _context.Semesters
                .FirstOrDefaultAsync(s => s.Id == id);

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
