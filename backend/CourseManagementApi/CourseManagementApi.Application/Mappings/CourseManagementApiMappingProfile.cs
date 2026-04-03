using AutoMapper;
using CourseManagementApi.Application.DTOs.Course;
using CourseManagementApi.Domain.Entities;

namespace CourseManagementApi.Application.Mappings
{
    /// <summary>
    /// AutoMapper profile for CourseManagementApi entity-DTO mappings
    /// </summary>
    public class CourseManagementApiMappingProfile : Profile
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CourseManagementApiMappingProfile"/> class
        /// and configures all entity to DTO mappings
        /// </summary>
        public CourseManagementApiMappingProfile()
        {
            // Course -> CourseDetailDto
            CreateMap<Course, CourseDetailDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CourseCode, opt => opt.MapFrom(src => src.CourseCode))
                .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.CourseName))
                .ForMember(dest => dest.CourseUnit, opt => opt.MapFrom(src => src.CourseUnit))
                .ForMember(dest => dest.NoofSeats, opt => opt.MapFrom(src => src.NoofSeats))
                .ForMember(dest => dest.CreationDate, opt => opt.MapFrom(src => src.CreationDate))
                .ForMember(dest => dest.UpdationDate, opt => opt.MapFrom(src => src.UpdationDate));

            // Course -> CourseSummaryDto
            CreateMap<Course, CourseSummaryDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CourseCode, opt => opt.MapFrom(src => src.CourseCode))
                .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.CourseName))
                .ForMember(dest => dest.CourseUnit, opt => opt.MapFrom(src => src.CourseUnit))
                .ForMember(dest => dest.NoofSeats, opt => opt.MapFrom(src => src.NoofSeats));

            // Course -> CourseAvailabilityDto
            CreateMap<Course, CourseAvailabilityDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.CourseCode, opt => opt.MapFrom(src => src.CourseCode))
                .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.CourseName))
                .ForMember(dest => dest.TotalSeats, opt => opt.MapFrom(src => src.NoofSeats))
                .ForMember(dest => dest.AvailableSeats, opt => opt.Ignore())
                .ForMember(dest => dest.EnrolledCount, opt => opt.Ignore())
                .ForMember(dest => dest.IsAvailable, opt => opt.Ignore());

            // CreateCourseDto -> Course
            CreateMap<CreateCourseDto, Course>()
                .ForMember(dest => dest.CourseCode, opt => opt.MapFrom(src => src.CourseCode))
                .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.CourseName))
                .ForMember(dest => dest.CourseUnit, opt => opt.MapFrom(src => src.CourseUnit))
                .ForMember(dest => dest.NoofSeats, opt => opt.MapFrom(src => src.NoofSeats))
                .ForMember(dest => dest.CreationDate, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdationDate, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CourseEnrolls, opt => opt.Ignore());

            // UpdateCourseDto -> Course
            CreateMap<UpdateCourseDto, Course>()
                .ForMember(dest => dest.CourseCode, opt => opt.MapFrom(src => src.CourseCode))
                .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.CourseName))
                .ForMember(dest => dest.CourseUnit, opt => opt.MapFrom(src => src.CourseUnit))
                .ForMember(dest => dest.NoofSeats, opt => opt.MapFrom(src => src.NoofSeats))
                .ForMember(dest => dest.UpdationDate, opt => opt.MapFrom(src => DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreationDate, opt => opt.Ignore())
                .ForMember(dest => dest.CourseEnrolls, opt => opt.Ignore());

            // Course -> CourseCodeAvailabilityResultDto
            CreateMap<Course, CourseCodeAvailabilityResultDto>()
                .ForMember(dest => dest.CourseCode, opt => opt.MapFrom(src => src.CourseCode))
                .ForMember(dest => dest.IsAvailable, opt => opt.Ignore())
                .ForMember(dest => dest.Message, opt => opt.Ignore());
        }
    }
}
