using AcademicReferenceApi.Domain.Entities;

namespace AcademicReferenceApi.Domain.Repositories;

public interface ISessionRepository
{
    Task<Session?> GetByIdAsync(int id);
    Task<IEnumerable<Session>> GetAllAsync();
    Task<Session> AddAsync(Session session);
    Task<Session> UpdateAsync(Session session);
    Task<bool> DeleteAsync(int id);
}