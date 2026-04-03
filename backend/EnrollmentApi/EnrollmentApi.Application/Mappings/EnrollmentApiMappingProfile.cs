using AutoMapper;
using EnrollmentApi.Application.DTOs.CourseEnroll;
using EnrollmentApi.Domain.Entities;

namespace EnrollmentApi.Application.Mappings
{
    /// <summary>
    /// AutoMapper profile for EnrollmentApi entity-to-DTO mappings.
    /// Defines bidirectional mappings between domain entities and their corresponding DTOs.
    /// </summary>
    public class EnrollmentApiMappingProfile : Profile
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EnrollmentApiMappingProfile"/> class.
        /// Configures all entity-to-DTO mappings for the Enrollment domain.
        /// </summary>
        public EnrollmentApiMappingProfile()
        {
            // CourseEnroll -> CreateCourseEnrollDto
            CreateMap<CreateCourseEnrollDto, CourseEnroll>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.EnrollDate, opt => opt.Ignore())
                .ForMember(dest => dest.Student, opt => opt.Ignore())
                .ForMember(dest => dest.SessionNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.DepartmentNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.LevelNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.SemesterNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.CourseNavigation, opt => opt.Ignore());

            // CourseEnroll -> CourseEnrollDetailDto
            CreateMap<CourseEnroll, CourseEnrollDetailDto>()
                .ForMember(dest => dest.StudentName, opt => opt.Ignore())
                .ForMember(dest => dest.SessionName, opt => opt.Ignore())
                .ForMember(dest => dest.DepartmentName, opt => opt.Ignore())
                .ForMember(dest => dest.LevelName, opt => opt.Ignore())
                .ForMember(dest => dest.SemesterName, opt => opt.Ignore())
                .ForMember(dest => dest.CourseName, opt => opt.Ignore())
                .ForMember(dest => dest.CourseCode, opt => opt.Ignore())
                .ForMember(dest => dest.CourseUnits, opt => opt.Ignore());

            // CourseEnroll -> CourseEnrollSummaryDto
            CreateMap<CourseEnroll, CourseEnrollSummaryDto>()
                .ForMember(dest => dest.CourseName, opt => opt.Ignore())
                .ForMember(dest => dest.CourseCode, opt => opt.Ignore())
                .ForMember(dest => dest.SessionName, opt => opt.Ignore())
                .ForMember(dest => dest.SemesterName, opt => opt.Ignore());

            // CourseEnroll -> EnrollmentPrintDto
            CreateMap<CourseEnroll, EnrollmentPrintDto>()
                .ForMember(dest => dest.StudentName, opt => opt.Ignore())
                .ForMember(dest => dest.StudentEmail, opt => opt.Ignore())
                .ForMember(dest => dest.StudentPhoto, opt => opt.Ignore())
                .ForMember(dest => dest.SessionName, opt => opt.Ignore())
                .ForMember(dest => dest.DepartmentName, opt => opt.Ignore())
                .ForMember(dest => dest.LevelName, opt => opt.Ignore())
                .ForMember(dest => dest.SemesterName, opt => opt.Ignore())
                .ForMember(dest => dest.CourseName, opt => opt.Ignore())
                .ForMember(dest => dest.CourseCode, opt => opt.Ignore())
                .ForMember(dest => dest.CourseUnits, opt => opt.Ignore())
                .ForMember(dest => dest.EnrollmentDate, opt => opt.MapFrom(src => src.EnrollDate));

            // CourseEnroll -> EnrolledCourseDto
            CreateMap<CourseEnroll, EnrolledCourseDto>()
                .ForMember(dest => dest.CourseId, opt => opt.MapFrom(src => src.Course))
                .ForMember(dest => dest.CourseName, opt => opt.Ignore())
                .ForMember(dest => dest.CourseCode, opt => opt.Ignore())
                .ForMember(dest => dest.CourseUnits, opt => opt.Ignore())
                .ForMember(dest => dest.SessionName, opt => opt.Ignore())
                .ForMember(dest => dest.DepartmentName, opt => opt.Ignore())
                .ForMember(dest => dest.LevelName, opt => opt.Ignore())
                .ForMember(dest => dest.SemesterName, opt => opt.Ignore())
                .ForMember(dest => dest.EnrollmentDate, opt => opt.MapFrom(src => src.EnrollDate));

            // ValidateEnrollmentDto -> CourseEnroll (for validation purposes)
            CreateMap<ValidateEnrollmentDto, CourseEnroll>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.EnrollDate, opt => opt.Ignore())
                .ForMember(dest => dest.Student, opt => opt.Ignore())
                .ForMember(dest => dest.SessionNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.DepartmentNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.LevelNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.SemesterNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.CourseNavigation, opt => opt.Ignore());

            // BulkEnrollmentDto mappings
            CreateMap<BulkEnrollmentDto, CourseEnroll>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.EnrollDate, opt => opt.Ignore())
                .ForMember(dest => dest.Student, opt => opt.Ignore())
                .ForMember(dest => dest.SessionNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.DepartmentNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.LevelNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.SemesterNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.CourseNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.Course, opt => opt.Ignore());

            // CourseEnroll -> EnrollmentFailureDto
            CreateMap<CourseEnroll, EnrollmentFailureDto>()
                .ForMember(dest => dest.CourseId, opt => opt.MapFrom(src => src.Course))
                .ForMember(dest => dest.Reason, opt => opt.Ignore());
        }
    }
}
