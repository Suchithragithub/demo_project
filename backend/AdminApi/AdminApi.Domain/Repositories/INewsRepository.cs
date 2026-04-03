using System.Collections.Generic;
using System.Threading.Tasks;
using AdminApi.Domain.Entities;

namespace AdminApi.Domain.Repositories
{
    public interface INewsRepository
    {
        Task<News?> GetByIdAsync(int id);
        Task<IEnumerable<News>> GetAllAsync();
        Task<News> AddAsync(News news);
        Task<News> UpdateAsync(News news);
        Task<bool> DeleteAsync(int id);
    }
}
