using System.Collections.Generic;
using System.Threading.Tasks;
using EnrollmentApi.Application.Models;
using EnrollmentApi.Domain.Entities;

namespace EnrollmentApi.Application.Interfaces
{
    public interface IEnrollmentApiService
    {
        Task<IEnumerable<EnrollmentHistoryDto>> GetEnrollmentHistoryAsync();

        Task<IEnumerable<PrintableEnrollmentDto>> GetPrintableEnrollmentsByCourseAsync(int courseId);

        Task<bool> CheckStudentEnrollmentExistsAsync(int courseId, string studentRegno);

        Task<int> GetCourseEnrollmentCountAsync(int courseId);

        Task<int?> GetCourseSeatLimitAsync(int courseId);

        Task<IEnumerable<CourseEnrollDetailsDto>> GetEnrollmentHistoryByStudentAsync(string studentRegno);

        Task<CourseEnroll> CreateEnrollmentAsync(string studentRegno, string pincode, int session, int department, int level, int course, int semester);

        Task<Student?> GetStudentByRegnoAsync(string studentRegno);

        Task<IEnumerable<Session>> GetAllSessionsAsync();

        Task<IEnumerable<Department>> GetAllDepartmentsAsync();

        Task<IEnumerable<Level>> GetAllLevelsAsync();

        Task<IEnumerable<Semester>> GetAllSemestersAsync();

        Task<IEnumerable<Course>> GetAllCoursesAsync();

        Task<CourseEnrollDetailsDto?> GetPrintableCourseEnrollDetailsAsync(string studentRegno);
    }
}