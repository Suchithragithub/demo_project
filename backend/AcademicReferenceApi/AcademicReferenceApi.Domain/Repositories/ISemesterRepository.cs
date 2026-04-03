using AcademicReferenceApi.Domain.Entities;

namespace AcademicReferenceApi.Domain.Repositories;

public interface ISemesterRepository
{
    Task<Semester?> GetByIdAsync(int id);
    Task<IEnumerable<Semester>> GetAllAsync();
    Task<Semester> AddAsync(Semester semester);
    Task<Semester> UpdateAsync(Semester semester);
    Task<bool> DeleteAsync(int id);
}