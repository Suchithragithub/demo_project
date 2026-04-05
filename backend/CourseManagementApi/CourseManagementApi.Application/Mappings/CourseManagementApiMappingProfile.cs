using AutoMapper;
using CourseManagementApi.Domain.Entities;
using CourseManagementApi.Application.DTOs.Course;

namespace CourseManagementApi.Application.Mappings;

public class CourseManagementApiMappingProfile : Profile
{
    public CourseManagementApiMappingProfile()
    {
        // Course Entity → CourseDetailDto
        CreateMap<Course, CourseDetailDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.CourseCode, opt => opt.MapFrom(src => src.CourseCode))
            .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.CourseName))
            .ForMember(dest => dest.CourseUnit, opt => opt.MapFrom(src => src.CourseUnit))
            .ForMember(dest => dest.TotalSeats, opt => opt.MapFrom(src => src.NoofSeats))   // Entity NoofSeats → DTO TotalSeats
            .ForMember(dest => dest.CreationDate, opt => opt.MapFrom(src => src.CreationDate))
            .ForMember(dest => dest.UpdationDate, opt => opt.MapFrom(src => src.UpdationDate));

        // Course Entity → CourseSummaryDto
        CreateMap<Course, CourseSummaryDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.CourseCode, opt => opt.MapFrom(src => src.CourseCode))
            .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.CourseName))
            .ForMember(dest => dest.CourseUnit, opt => opt.MapFrom(src => src.CourseUnit))
            .ForMember(dest => dest.TotalSeats, opt => opt.MapFrom(src => src.NoofSeats));

        // CreateCourseDto → Course Entity
        CreateMap<CreateCourseDto, Course>()
            .ForMember(dest => dest.CourseCode, opt => opt.MapFrom(src => src.CourseCode))
            .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.CourseName))
            .ForMember(dest => dest.CourseUnit, opt => opt.MapFrom(src => src.CourseUnit))
            .ForMember(dest => dest.NoofSeats, opt => opt.MapFrom(src => src.TotalSeats))   // DTO TotalSeats → Entity NoofSeats
            .ForMember(dest => dest.CreationDate, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        // UpdateCourseDto → Course Entity
        CreateMap<UpdateCourseDto, Course>()
            .ForMember(dest => dest.CourseCode, opt => opt.MapFrom(src => src.CourseCode))
            .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.CourseName))
            .ForMember(dest => dest.CourseUnit, opt => opt.MapFrom(src => src.CourseUnit))
            .ForMember(dest => dest.NoofSeats, opt => opt.MapFrom(src => src.TotalSeats))
            .ForMember(dest => dest.UpdationDate, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.Id, opt => opt.Ignore());
    }
}