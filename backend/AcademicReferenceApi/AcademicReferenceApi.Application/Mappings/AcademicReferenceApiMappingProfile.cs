using AutoMapper;
using AcademicReferenceApi.Domain.Entities;
using AcademicReferenceApi.Application.DTOs.Session;
using AcademicReferenceApi.Application.DTOs.Department;
using AcademicReferenceApi.Application.DTOs.Level;
using AcademicReferenceApi.Application.DTOs.Semester;

namespace AcademicReferenceApi.Application.Mappings
{
    /// <summary>
    /// AutoMapper profile for AcademicReferenceApi entity-DTO mappings.
    /// Defines bidirectional mappings between domain entities and their corresponding DTOs.
    /// </summary>
    public class AcademicReferenceApiMappingProfile : Profile
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AcademicReferenceApiMappingProfile"/> class.
        /// Configures all entity to DTO mappings for the Academic Reference domain.
        /// </summary>
        public AcademicReferenceApiMappingProfile()
        {
            // Session mappings
            CreateMap<Session, SessionResponseDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.SessionName, opt => opt.MapFrom(src => src.SessionName))
                .ForMember(dest => dest.CreationDate, opt => opt.MapFrom(src => src.CreationDate));

            CreateMap<CreateSessionDto, Session>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.SessionName, opt => opt.MapFrom(src => src.SessionName))
                .ForMember(dest => dest.CreationDate, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.CourseEnrolls, opt => opt.Ignore());

            CreateMap<UpdateSessionDto, Session>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.SessionName, opt => opt.MapFrom(src => src.SessionName))
                .ForMember(dest => dest.CreationDate, opt => opt.Ignore())
                .ForMember(dest => dest.CourseEnrolls, opt => opt.Ignore());

            // Department mappings
            CreateMap<Department, DepartmentResponseDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.DepartmentName))
                .ForMember(dest => dest.CreationDate, opt => opt.MapFrom(src => src.CreationDate));

            CreateMap<CreateDepartmentDto, Department>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.DepartmentName))
                .ForMember(dest => dest.CreationDate, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.CourseEnrolls, opt => opt.Ignore());

            CreateMap<UpdateDepartmentDto, Department>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.DepartmentName))
                .ForMember(dest => dest.CreationDate, opt => opt.Ignore())
                .ForMember(dest => dest.CourseEnrolls, opt => opt.Ignore());

            // Level mappings
            CreateMap<Level, LevelResponseDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.LevelName, opt => opt.MapFrom(src => src.LevelName))
                .ForMember(dest => dest.CreationDate, opt => opt.MapFrom(src => src.CreationDate));

            CreateMap<CreateLevelDto, Level>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.LevelName, opt => opt.MapFrom(src => src.LevelName))
                .ForMember(dest => dest.CreationDate, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.CourseEnrolls, opt => opt.Ignore());

            CreateMap<UpdateLevelDto, Level>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.LevelName, opt => opt.MapFrom(src => src.LevelName))
                .ForMember(dest => dest.CreationDate, opt => opt.Ignore())
                .ForMember(dest => dest.CourseEnrolls, opt => opt.Ignore());

            // Semester mappings
            CreateMap<Semester, SemesterResponseDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.SemesterName, opt => opt.MapFrom(src => src.SemesterName))
                .ForMember(dest => dest.CreationDate, opt => opt.MapFrom(src => src.CreationDate))
                .ForMember(dest => dest.UpdationDate, opt => opt.MapFrom(src => src.UpdationDate));

            CreateMap<CreateSemesterDto, Semester>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.SemesterName, opt => opt.MapFrom(src => src.SemesterName))
                .ForMember(dest => dest.CreationDate, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdationDate, opt => opt.Ignore())
                .ForMember(dest => dest.CourseEnrolls, opt => opt.Ignore());

            CreateMap<UpdateSemesterDto, Semester>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.SemesterName, opt => opt.MapFrom(src => src.SemesterName))
                .ForMember(dest => dest.CreationDate, opt => opt.Ignore())
                .ForMember(dest => dest.UpdationDate, opt => opt.MapFrom(src => DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")))
                .ForMember(dest => dest.CourseEnrolls, opt => opt.Ignore());
        }
    }
}
