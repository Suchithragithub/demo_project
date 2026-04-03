using System.Collections.Generic;
using System.Threading.Tasks;
using CourseManagementApi.Domain.Entities;

namespace CourseManagementApi.Domain.Repositories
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
