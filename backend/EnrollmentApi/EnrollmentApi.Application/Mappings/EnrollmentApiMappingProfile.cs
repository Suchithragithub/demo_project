using AutoMapper;
using EnrollmentApi.Application.DTOs.CourseEnroll;
using EnrollmentApi.Domain.Entities;

namespace EnrollmentApi.Application.Mappings
{
    public class EnrollmentApiMappingProfile : Profile
    {
        public EnrollmentApiMappingProfile()
        {
            // CreateCourseEnrollDto -> CourseEnroll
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
            // All name/detail fields are ignored here because the entities only have Id.
            // The service must populate these manually after joining related data.
            CreateMap<CourseEnroll, CourseEnrollDetailDto>()
                .ForMember(dest => dest.SessionId,      opt => opt.MapFrom(src => src.Session))
                .ForMember(dest => dest.DepartmentId,   opt => opt.MapFrom(src => src.Department))
                .ForMember(dest => dest.LevelId,        opt => opt.MapFrom(src => src.Level))
                .ForMember(dest => dest.SemesterId,     opt => opt.MapFrom(src => src.Semester))
                .ForMember(dest => dest.CourseId,       opt => opt.MapFrom(src => src.Course))
                .ForMember(dest => dest.StudentName,    opt => opt.Ignore())
                .ForMember(dest => dest.StudentEmail,   opt => opt.Ignore())
                .ForMember(dest => dest.StudentCgpa,    opt => opt.Ignore())
                .ForMember(dest => dest.SessionName,    opt => opt.Ignore())
                .ForMember(dest => dest.DepartmentName, opt => opt.Ignore())
                .ForMember(dest => dest.DepartmentShortName, opt => opt.Ignore())
                .ForMember(dest => dest.LevelName,      opt => opt.Ignore())
                .ForMember(dest => dest.SemesterName,   opt => opt.Ignore())
                .ForMember(dest => dest.CourseName,     opt => opt.Ignore())
                .ForMember(dest => dest.CourseCode,     opt => opt.Ignore())
                .ForMember(dest => dest.CourseUnit,     opt => opt.Ignore())  // ← CourseUnit not CourseUnits
                .ForMember(dest => dest.TotalSeats,     opt => opt.Ignore())
                .ForMember(dest => dest.PostingDate,    opt => opt.Ignore())
                .ForMember(dest => dest.UpdationDate,   opt => opt.Ignore());

            // CourseEnroll -> CourseEnrollSummaryDto
            CreateMap<CourseEnroll, CourseEnrollSummaryDto>()
                .ForMember(dest => dest.CourseName,  opt => opt.Ignore())
                .ForMember(dest => dest.CourseCode,  opt => opt.Ignore())
                .ForMember(dest => dest.SessionName, opt => opt.Ignore())
                .ForMember(dest => dest.SemesterName, opt => opt.Ignore());

            // CourseEnroll -> EnrollmentPrintDto
            // EnrollmentPrintDto has NO individual course fields —
            // it has List<EnrolledCourseDto> EnrolledCourses populated by the service.
            CreateMap<CourseEnroll, EnrollmentPrintDto>()
                .ForMember(dest => dest.StudentName,      opt => opt.Ignore())
                .ForMember(dest => dest.StudentEmail,     opt => opt.Ignore())
                .ForMember(dest => dest.StudentCgpa,      opt => opt.Ignore())
                .ForMember(dest => dest.StudentPhoto,     opt => opt.Ignore())
                .ForMember(dest => dest.SessionName,      opt => opt.Ignore())
                .ForMember(dest => dest.DepartmentName,   opt => opt.Ignore())
                .ForMember(dest => dest.DepartmentShortName, opt => opt.Ignore())
                .ForMember(dest => dest.LevelName,        opt => opt.Ignore())
                .ForMember(dest => dest.SemesterName,     opt => opt.Ignore())
                .ForMember(dest => dest.EnrolledCourses,  opt => opt.Ignore())  // ← populated by service
                .ForMember(dest => dest.TotalUnits,       opt => opt.Ignore())
                .ForMember(dest => dest.GeneratedDate,    opt => opt.Ignore());

            // CourseEnroll -> EnrolledCourseDto
            // EnrolledCourseDto only has EnrollmentId, CourseCode, CourseName,
            // CourseUnit, EnrollmentDate — no session/dept/level/semester fields
            CreateMap<CourseEnroll, EnrolledCourseDto>()
                .ForMember(dest => dest.EnrollmentId,    opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CourseName,      opt => opt.Ignore())  // no name on Course entity
                .ForMember(dest => dest.CourseCode,      opt => opt.Ignore())  // no code on Course entity
                .ForMember(dest => dest.CourseUnit,      opt => opt.Ignore())  // no unit on Course entity
                .ForMember(dest => dest.EnrollmentDate,  opt => opt.MapFrom(src => src.EnrollDate));

            // ValidateEnrollmentDto -> CourseEnroll
            CreateMap<ValidateEnrollmentDto, CourseEnroll>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.EnrollDate, opt => opt.Ignore())
                .ForMember(dest => dest.Student, opt => opt.Ignore())
                .ForMember(dest => dest.SessionNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.DepartmentNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.LevelNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.SemesterNavigation, opt => opt.Ignore())
                .ForMember(dest => dest.CourseNavigation, opt => opt.Ignore());

            // BulkEnrollmentDto -> CourseEnroll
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
            // FailureReason not Reason — CourseId/CourseCode/CourseName ignored
            // (no properties on Course entity to map from)
            CreateMap<CourseEnroll, EnrollmentFailureDto>()
                .ForMember(dest => dest.CourseId,      opt => opt.MapFrom(src => src.Course))
                .ForMember(dest => dest.CourseCode,    opt => opt.Ignore())
                .ForMember(dest => dest.CourseName,    opt => opt.Ignore())
                .ForMember(dest => dest.FailureReason, opt => opt.Ignore())  // ← FailureReason not Reason
                .ForMember(dest => dest.ErrorMessages, opt => opt.Ignore());
        }
    }
}