using System.Collections.Generic;
using System.Threading.Tasks;
using EnrollmentApi.Domain.Entities;

namespace EnrollmentApi.Domain.Repositories
{
    public interface ICourseEnrollRepository
    {
        Task<CourseEnroll?> GetByIdAsync(int id);
        Task<IEnumerable<CourseEnroll>> GetAllAsync();
        Task<CourseEnroll> AddAsync(CourseEnroll courseEnroll);
        Task<CourseEnroll> UpdateAsync(CourseEnroll courseEnroll);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<CourseEnroll>> GetByStudentRegnoAsync(string studentRegno);
        Task<IEnumerable<CourseEnroll>> GetBySessionAsync(int session);
        Task<IEnumerable<CourseEnroll>> GetByDepartmentAsync(int department);
        Task<IEnumerable<CourseEnroll>> GetByLevelAsync(int level);
        Task<IEnumerable<CourseEnroll>> GetBySemesterAsync(int semester);
        Task<IEnumerable<CourseEnroll>> GetByCourseAsync(int course);
        Task<bool> ExistsAsync(string studentRegno, int session, int department, int level, int semester, int course);
        Task<int> GetEnrollmentCountByCourseAsync(int course);
    }
}
