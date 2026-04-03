using System.Collections.Generic;
using System.Threading.Tasks;
using AcademicReferenceApi.Domain.Entities;

namespace AcademicReferenceApi.Domain.Repositories
{
    public interface ICourseEnrollRepository
    {
        Task<CourseEnroll?> GetByIdAsync(int id);
        Task<IEnumerable<CourseEnroll>> GetAllAsync();
        Task<CourseEnroll> AddAsync(CourseEnroll courseEnroll);
        Task<CourseEnroll> UpdateAsync(CourseEnroll courseEnroll);
        Task<bool> DeleteAsync(int id);
    }
}
