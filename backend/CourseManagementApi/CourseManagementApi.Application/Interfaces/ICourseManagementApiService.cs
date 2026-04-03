using System.Collections.Generic;
using System.Threading.Tasks;
using CourseManagementApi.Application.DTOs.Admin;

namespace CourseManagementApi.Application.Interfaces
{
    public interface ICourseManagementApiService
    {
        Task<CreateCourseResponseDto> CreateCourseAsync(CreateCourseDto request);
        Task<DeleteCourseResponseDto> DeleteCourseAsync(int courseId);
        Task<IEnumerable<CourseListDto>> GetAllCoursesAsync();
        Task<UpdateCourseResponseDto> UpdateCourseAsync(int id, UpdateCourseDto request);
        Task<CourseDetailDto?> GetCourseByIdAsync(int id);
    }
}