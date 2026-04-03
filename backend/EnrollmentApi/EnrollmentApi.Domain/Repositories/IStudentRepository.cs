using System.Collections.Generic;
using System.Threading.Tasks;
using EnrollmentApi.Domain.Entities;

namespace EnrollmentApi.Domain.Repositories
{
    public interface IStudentRepository
    {
        Task<Student?> GetByIdAsync(string studentRegno);
        Task<IEnumerable<Student>> GetAllAsync();
        Task<Student> AddAsync(Student student);
        Task<Student> UpdateAsync(Student student);
        Task<bool> DeleteAsync(string studentRegno);
    }
}