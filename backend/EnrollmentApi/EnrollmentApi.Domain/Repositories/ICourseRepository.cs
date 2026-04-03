using System.Collections.Generic;
using System.Threading.Tasks;
using EnrollmentApi.Domain.Entities;

namespace EnrollmentApi.Domain.Repositories
{
    public interface ICourseRepository
    {
        Task<Course?> GetByIdAsync(int id);
        Task<IEnumerable<Course>> GetAllAsync();
        Task<Course> AddAsync(Course course);
        Task<Course> UpdateAsync(Course course);
        Task<bool> DeleteAsync(int id);
    }
}