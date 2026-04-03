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
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<Student?> GetByIdAsync(string studentRegno)
        {
            if (string.IsNullOrWhiteSpace(studentRegno))
            {
                return null;
            }

            return await _context.Students
                .Include(s => s.CourseEnrolls)
                .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno);
        }

        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _context.Students
                .Include(s => s.CourseEnrolls)
                .ToListAsync();
        }

        public async Task<Student> AddAsync(Student student)
        {
            if (student == null)
            {
                throw new ArgumentNullException(nameof(student));
            }

            if (string.IsNullOrWhiteSpace(student.StudentRegno))
            {
                throw new ArgumentException("Student registration number cannot be null or empty.", nameof(student));
            }

            // Set creation date if not already set
            if (student.Creationdate == null)
            {
                student.Creationdate = DateTime.UtcNow;
            }

            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();

            return student;
        }

        public async Task<Student> UpdateAsync(Student student)
        {
            if (student == null)
            {
                throw new ArgumentNullException(nameof(student));
            }

            if (string.IsNullOrWhiteSpace(student.StudentRegno))
            {
                throw new ArgumentException("Student registration number cannot be null or empty.", nameof(student));
            }

            var existingStudent = await _context.Students
                .FirstOrDefaultAsync(s => s.StudentRegno == student.StudentRegno);

            if (existingStudent == null)
            {
                throw new InvalidOperationException($"Student with registration number '{student.StudentRegno}' not found.");
            }

            // Update properties
            existingStudent.StudentPhoto = student.StudentPhoto;
            existingStudent.Password = student.Password;
            existingStudent.StudentName = student.StudentName;
            existingStudent.Pincode = student.Pincode;
            existingStudent.Session = student.Session;
            existingStudent.Department = student.Department;
            existingStudent.Semester = student.Semester;
            existingStudent.Cgpa = student.Cgpa;
            existingStudent.UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

            _context.Students.Update(existingStudent);
            await _context.SaveChangesAsync();

            return existingStudent;
        }

        public async Task<bool> DeleteAsync(string studentRegno)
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

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}