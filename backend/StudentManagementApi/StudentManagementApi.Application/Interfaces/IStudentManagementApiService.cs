using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StudentManagementApi.Domain.Entities;

namespace StudentManagementApi.Application.Interfaces
{
    public interface IStudentManagementApiService
    {
        Task<bool> CheckStudentRegistrationAvailabilityAsync(string regno);

        // Single signature — takes nullable photo and cgpa (the more flexible overload)
        Task<bool> UpdateStudentProfileAsync(string studentRegno, string studentName, string? photo, decimal? cgpa);

        // Single signature — removed the duplicate
        Task<Student?> GetStudentByRegnoAsync(string regid);

        Task<bool> DeleteStudentAsync(string studentRegno);

        Task<bool> ResetStudentPasswordAsync(string studentRegno, string newPassword);

        Task<IEnumerable<Student>> GetAllStudentsAsync();

        Task<Student> CreateStudentAsync(string studentName, string studentRegno, string password, string pincode);

        Task<IEnumerable<UserLog>> GetAllUserLogsAsync();

        Task<Student?> GetStudentByPasswordAsync(string password);

        Task<bool> UpdateStudentPasswordAsync(string studentRegno, string newPassword);

        Task<Student?> AuthenticateStudentAsync(string regno, string password);

        Task<UserLog> CreateUserLogAsync(string studentRegno, string userIp, int status);

        Task<bool> UpdateUserLogLogoutAsync(string studentRegno, DateTime logoutDate);

        Task<IEnumerable<Student>> GetStudentsByPincodeAsync(string pincode);
    }
}