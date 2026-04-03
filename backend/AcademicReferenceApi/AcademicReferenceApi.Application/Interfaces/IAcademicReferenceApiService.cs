using System.Collections.Generic;
using System.Threading.Tasks;
using AcademicReferenceApi.Domain.Entities;

namespace AcademicReferenceApi.Application.Interfaces
{
    public interface IAcademicReferenceApiService
    {
        Task<Department> CreateDepartmentAsync(string departmentName);

        Task<bool> DeleteDepartmentAsync(int id);

        Task<IEnumerable<Department>> GetAllDepartmentsAsync();

        Task<Level> CreateLevelAsync(string levelName);

        Task<bool> DeleteLevelAsync(int id);

        Task<IEnumerable<Level>> GetAllLevelsAsync();

        Task<Semester> CreateSemesterAsync(string semesterName);

        Task<bool> DeleteSemesterAsync(int id);

        Task<IEnumerable<Semester>> GetAllSemestersAsync();

        Task<Session> CreateSessionAsync(string sessionName);

        Task<bool> DeleteSessionAsync(int id);

        Task<IEnumerable<Session>> GetAllSessionsAsync();
    }
}
