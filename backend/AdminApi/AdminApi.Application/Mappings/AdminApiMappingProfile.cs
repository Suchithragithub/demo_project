using AutoMapper;
using AdminApi.Domain.Entities;
using AdminApi.Application.DTOs.Admin;
using AdminApi.Application.DTOs.Auth;
using AdminApi.Application.DTOs.News;

namespace AdminApi.Application.Mappings
{
    public class AdminApiMappingProfile : Profile
    {
        public AdminApiMappingProfile()
        {
            // ============================================
            // Admin Mappings
            // ============================================

            // Admin Entity → AdminResponseDto
            CreateMap<Admin, AdminResponseDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Username))   // Entity has Username → DTO has UserName
                .ForMember(dest => dest.UpdationDate, opt => opt.MapFrom(src => src.UpdationDate));

            // UpdateAdminDto → Admin Entity
            CreateMap<UpdateAdminDto, Admin>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.UserName))   // DTO UserName → Entity Username
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Password, opt => opt.Ignore())
                .ForMember(dest => dest.CreationDate, opt => opt.Ignore());

            // ChangePasswordDto → Admin (only password update)
            CreateMap<ChangePasswordDto, Admin>()
                .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.NewPassword))
                .ForMember(dest => dest.UpdationDate, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Username, opt => opt.Ignore())
                .ForMember(dest => dest.CreationDate, opt => opt.Ignore());

            // AdminLoginDto (from Auth) → Admin Entity
            CreateMap<AdminLoginDto, Admin>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Username))
                .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreationDate, opt => opt.Ignore())
                .ForMember(dest => dest.UpdationDate, opt => opt.Ignore());

            // ============================================
            // News Mappings
            // ============================================

            // News Entity → NewsResponseDto
            CreateMap<News, NewsResponseDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.NewsTitle, opt => opt.MapFrom(src => src.Newstitle))
                .ForMember(dest => dest.NewsDecription, opt => opt.MapFrom(src => src.NewsDescription))
                .ForMember(dest => dest.PostingDate, opt => opt.MapFrom(src => src.PostingDate));

            // News Entity → NewsSummaryDto
            CreateMap<News, NewsSummaryDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.NewsTitle, opt => opt.MapFrom(src => src.Newstitle))
                .ForMember(dest => dest.PostingDate, opt => opt.MapFrom(src => src.PostingDate));

            // CreateNewsDto → News Entity
            CreateMap<CreateNewsDto, News>()
                .ForMember(dest => dest.Newstitle, opt => opt.MapFrom(src => src.NewsTitle))
                .ForMember(dest => dest.NewsDescription, opt => opt.MapFrom(src => src.NewsDecription))
                .ForMember(dest => dest.PostingDate, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            // UpdateNewsDto → News Entity
            CreateMap<UpdateNewsDto, News>()
                .ForMember(dest => dest.Newstitle, opt => opt.MapFrom(src => src.NewsTitle))
                .ForMember(dest => dest.NewsDescription, opt => opt.MapFrom(src => src.NewsDecription))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.PostingDate, opt => opt.Ignore());
        }
    }
}