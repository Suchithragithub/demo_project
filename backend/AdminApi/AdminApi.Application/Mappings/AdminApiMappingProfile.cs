using AutoMapper;
using AdminApi.Domain.Entities;
using AdminApi.Application.DTOs.Admin;
using AdminApi.Application.DTOs.News;

namespace AdminApi.Application.Mappings
{
    /// <summary>
    /// AutoMapper profile for AdminApi microservice entity-DTO mappings.
    /// Defines bidirectional mappings between domain entities and their corresponding DTOs.
    /// </summary>
    public class AdminApiMappingProfile : Profile
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AdminApiMappingProfile"/> class.
        /// Configures all entity to DTO mappings for the AdminApi microservice.
        /// </summary>
        public AdminApiMappingProfile()
        {
            // ============================================
            // Admin Entity Mappings
            // ============================================

            // Admin -> AdminResponseDto
            CreateMap<Admin, AdminResponseDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username))
                .ForMember(dest => dest.CreationDate, opt => opt.MapFrom(src => src.CreationDate))
                .ForMember(dest => dest.UpdationDate, opt => opt.MapFrom(src => src.UpdationDate));

            // UpdateAdminDto -> Admin
            CreateMap<UpdateAdminDto, Admin>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username))
                .ForMember(dest => dest.UpdationDate, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Password, opt => opt.Ignore())
                .ForMember(dest => dest.CreationDate, opt => opt.Ignore());

            // ChangePasswordDto -> Admin (for password update operations)
            CreateMap<ChangePasswordDto, Admin>()
                .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.NewPassword))
                .ForMember(dest => dest.UpdationDate, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Username, opt => opt.Ignore())
                .ForMember(dest => dest.CreationDate, opt => opt.Ignore());

            // AdminLoginDto -> Admin (for authentication operations)
            CreateMap<AdminLoginDto, Admin>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username))
                .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreationDate, opt => opt.Ignore())
                .ForMember(dest => dest.UpdationDate, opt => opt.Ignore());

            // ============================================
            // News Entity Mappings
            // ============================================

            // News -> NewsResponseDto
            CreateMap<News, NewsResponseDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Newstitle, opt => opt.MapFrom(src => src.Newstitle))
                .ForMember(dest => dest.NewsDescription, opt => opt.MapFrom(src => src.NewsDescription))
                .ForMember(dest => dest.PostingDate, opt => opt.MapFrom(src => src.PostingDate));

            // News -> NewsSummaryDto
            CreateMap<News, NewsSummaryDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Newstitle, opt => opt.MapFrom(src => src.Newstitle))
                .ForMember(dest => dest.PostingDate, opt => opt.MapFrom(src => src.PostingDate));

            // CreateNewsDto -> News
            CreateMap<CreateNewsDto, News>()
                .ForMember(dest => dest.Newstitle, opt => opt.MapFrom(src => src.Newstitle))
                .ForMember(dest => dest.NewsDescription, opt => opt.MapFrom(src => src.NewsDescription))
                .ForMember(dest => dest.PostingDate, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            // UpdateNewsDto -> News
            CreateMap<UpdateNewsDto, News>()
                .ForMember(dest => dest.Newstitle, opt => opt.MapFrom(src => src.Newstitle))
                .ForMember(dest => dest.NewsDescription, opt => opt.MapFrom(src => src.NewsDescription))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.PostingDate, opt => opt.Ignore());
        }
    }
}
