using System.Collections.Generic;
using System.Threading.Tasks;
using StudentManagementApi.Domain.Entities;

namespace StudentManagementApi.Domain.Repositories
{
    public interface IUserLogRepository
    {
        Task<UserLog?> GetByIdAsync(int id);
        Task<IEnumerable<UserLog>> GetAllAsync();
        Task<UserLog> AddAsync(UserLog userLog);
        Task<UserLog> UpdateAsync(UserLog userLog);
        Task<bool> DeleteAsync(int id);
    }
}