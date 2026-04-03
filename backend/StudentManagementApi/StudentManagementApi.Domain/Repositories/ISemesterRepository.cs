using System.Collections.Generic;
using System.Threading.Tasks;
using StudentManagementApi.Domain.Entities;

namespace StudentManagementApi.Domain.Repositories
{
    public interface ISemesterRepository
    {
        Task<Semester?> GetByIdAsync(string semesterId);
        Task<IEnumerable<Semester>> GetAllAsync();
        Task<Semester> AddAsync(Semester semester);
        Task<Semester> UpdateAsync(Semester semester);
        Task<bool> DeleteAsync(string semesterId);
    }
}