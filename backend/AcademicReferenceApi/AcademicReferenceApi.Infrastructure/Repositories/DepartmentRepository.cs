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
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly ApplicationDbContext _context;

        public DepartmentRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<Department?> GetByIdAsync(int id)
        {
            return await _context.Departments
                .Include(d => d.CourseEnrolls)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<IEnumerable<Department>> GetAllAsync()
        {
            return await _context.Departments
                .Include(d => d.CourseEnrolls)
                .ToListAsync();
        }

        public async Task<Department> AddAsync(Department department)
        {
            if (department == null)
            {
                throw new ArgumentNullException(nameof(department));
            }

            if (!department.CreationDate.HasValue)
            {
                department.CreationDate = DateTime.UtcNow;
            }

            await _context.Departments.AddAsync(department);
            await _context.SaveChangesAsync();
            return department;
        }

        public async Task<Department> UpdateAsync(Department department)
        {
            if (department == null)
            {
                throw new ArgumentNullException(nameof(department));
            }

            var existingDepartment = await _context.Departments
                .FirstOrDefaultAsync(d => d.Id == department.Id);

            if (existingDepartment == null)
            {
                throw new InvalidOperationException($"Department with ID {department.Id} not found.");
            }

            existingDepartment.DepartmentName = department.DepartmentName;

            _context.Departments.Update(existingDepartment);
            await _context.SaveChangesAsync();
            return existingDepartment;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var department = await _context.Departments
                .FirstOrDefaultAsync(d => d.Id == id);

            if (department == null)
            {
                return false;
            }

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}