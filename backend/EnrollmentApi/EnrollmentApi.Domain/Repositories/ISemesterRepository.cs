using System.Collections.Generic;
using System.Threading.Tasks;
using EnrollmentApi.Domain.Entities;

namespace EnrollmentApi.Domain.Repositories
{
    public interface ISemesterRepository
    {
        Task<Semester?> GetByIdAsync(int id);
        Task<IEnumerable<Semester>> GetAllAsync();
        Task<Semester> AddAsync(Semester semester);
        Task<Semester> UpdateAsync(Semester semester);
        Task<bool> DeleteAsync(int id);
    }
}