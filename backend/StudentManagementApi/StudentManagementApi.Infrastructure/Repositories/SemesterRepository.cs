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
    public class SemesterRepository : ISemesterRepository
    {
        private readonly ApplicationDbContext _context;

        public SemesterRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<Semester?> GetByIdAsync(string semesterId)
        {
            if (string.IsNullOrWhiteSpace(semesterId))
            {
                return null;
            }

            return await _context.Semesters
                .FirstOrDefaultAsync(s => s.SemesterName == semesterId);
        }

        public async Task<IEnumerable<Semester>> GetAllAsync()
        {
            return await _context.Semesters
                .OrderBy(s => s.Id)
                .ToListAsync();
        }

        public async Task<Semester> AddAsync(Semester semester)
        {
            if (semester == null)
            {
                throw new ArgumentNullException(nameof(semester));
            }

            semester.CreationDate = DateTime.UtcNow;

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

            existingSemester.SemesterName = semester.SemesterName;

            _context.Semesters.Update(existingSemester);
            await _context.SaveChangesAsync();

            return existingSemester;
        }

        public async Task<bool> DeleteAsync(string semesterId)
        {
            if (string.IsNullOrWhiteSpace(semesterId))
            {
                return false;
            }

            var semester = await _context.Semesters
                .FirstOrDefaultAsync(s => s.SemesterName == semesterId);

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