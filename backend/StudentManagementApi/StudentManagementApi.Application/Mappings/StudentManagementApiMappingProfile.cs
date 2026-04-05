using AutoMapper;
using StudentManagementApi.Application.DTOs.Student;
using StudentManagementApi.Application.DTOs.UserLog;
using StudentManagementApi.Domain.Entities;
using System;

namespace StudentManagementApi.Application.Mappings
{
    public class StudentManagementApiMappingProfile : Profile
    {
        public StudentManagementApiMappingProfile()
        {
            // ============================================================
            // Student Entity Mappings
            // ============================================================

            // Student -> StudentDetailDto
            // DTO uses: RegNo, Photo, FirstName, Cgpa, HasPincode, PostingDate, UpdationDate
            // Entity uses: StudentRegno, StudentPhoto, StudentName, Cgpa, Pincode, Creationdate, UpdationDate
            // DTO has no Session/Department/Semester — entity may not either, so all ignored
            // Student -> StudentDetailDto
            CreateMap<Student, StudentDetailDto>()
                .ForMember(dest => dest.RegNo,        opt => opt.MapFrom(src => src.StudentRegno))
                .ForMember(dest => dest.Photo,         opt => opt.MapFrom(src => src.StudentPhoto))
                .ForMember(dest => dest.FirstName,     opt => opt.MapFrom(src => src.StudentName))
                .ForMember(dest => dest.MiddleName,    opt => opt.Ignore())
                .ForMember(dest => dest.LastName,      opt => opt.Ignore())
                .ForMember(dest => dest.Gender,        opt => opt.Ignore())
                .ForMember(dest => dest.ContactNo,     opt => opt.Ignore())
                .ForMember(dest => dest.Email,         opt => opt.Ignore())
                .ForMember(dest => dest.Cgpa,          opt => opt.MapFrom(src => src.Cgpa))
                .ForMember(dest => dest.HasPincode,    opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.Pincode)))
                .ForMember(dest => dest.PostingDate,   opt => opt.MapFrom(src => src.Creationdate ?? DateTime.MinValue))
                .ForMember(dest => dest.UpdationDate,  opt => opt.MapFrom(src =>
                    src.UpdationDate != null ? DateTime.Parse(src.UpdationDate) : (DateTime?)null))
                .ForMember(dest => dest.Id,            opt => opt.Ignore()); // no Id on entity

            // Student -> StudentSummaryDto
            CreateMap<Student, StudentSummaryDto>()
                .ForMember(dest => dest.RegNo,        opt => opt.MapFrom(src => src.StudentRegno))
                .ForMember(dest => dest.FullName,     opt => opt.MapFrom(src => src.StudentName))
                .ForMember(dest => dest.Email,        opt => opt.Ignore())
                .ForMember(dest => dest.ContactNo,    opt => opt.Ignore())
                .ForMember(dest => dest.Cgpa,         opt => opt.MapFrom(src => src.Cgpa))
                .ForMember(dest => dest.PostingDate,  opt => opt.MapFrom(src => src.Creationdate ?? DateTime.MinValue))
                .ForMember(dest => dest.Id,           opt => opt.Ignore()); // no Id on entity

            // Student -> StudentAuthResponseDto
            CreateMap<Student, StudentAuthResponseDto>()
                .ForMember(dest => dest.RegNo,     opt => opt.MapFrom(src => src.StudentRegno))
                .ForMember(dest => dest.FullName,  opt => opt.MapFrom(src => src.StudentName))
                .ForMember(dest => dest.Email,     opt => opt.Ignore())
                .ForMember(dest => dest.Token,     opt => opt.Ignore())
                .ForMember(dest => dest.ExpiresAt, opt => opt.Ignore())
                .ForMember(dest => dest.Id,        opt => opt.Ignore()); // no Id on entity

            // CreateStudentDto -> Student
            CreateMap<CreateStudentDto, Student>()
                .ForMember(dest => dest.StudentRegno,  opt => opt.MapFrom(src => src.RegNo))
                .ForMember(dest => dest.StudentName,   opt => opt.MapFrom(src =>
                    string.IsNullOrWhiteSpace(src.MiddleName)
                        ? $"{src.FirstName} {src.LastName}".Trim()
                        : $"{src.FirstName} {src.MiddleName} {src.LastName}".Trim()))
                .ForMember(dest => dest.Password,      opt => opt.MapFrom(src => src.Password))
                .ForMember(dest => dest.StudentPhoto,  opt => opt.MapFrom(src => src.Photo))
                .ForMember(dest => dest.Cgpa,          opt => opt.MapFrom(src => src.Cgpa))
                .ForMember(dest => dest.Pincode,       opt => opt.MapFrom(src => src.Pincode))
                .ForMember(dest => dest.Creationdate,  opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdationDate,  opt => opt.Ignore())
                .ForMember(dest => dest.CourseEnrolls, opt => opt.Ignore());
            // No dest.Id to ignore — entity has no Id

            // UpdateStudentProfileDto -> Student
            CreateMap<UpdateStudentProfileDto, Student>()
                .ForMember(dest => dest.StudentName,   opt => opt.MapFrom(src =>
                    string.IsNullOrWhiteSpace(src.MiddleName)
                        ? $"{src.FirstName} {src.LastName}".Trim()
                        : $"{src.FirstName} {src.MiddleName} {src.LastName}".Trim()))
                .ForMember(dest => dest.StudentPhoto,  opt => opt.MapFrom(src => src.Photo))
                .ForMember(dest => dest.Cgpa,          opt => opt.MapFrom(src => src.Cgpa))
                .ForMember(dest => dest.UpdationDate,  opt => opt.MapFrom(src =>
                    DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")))
                .ForMember(dest => dest.StudentRegno,  opt => opt.Ignore())
                .ForMember(dest => dest.Password,      opt => opt.Ignore())
                .ForMember(dest => dest.Pincode,       opt => opt.Ignore())
                .ForMember(dest => dest.Creationdate,  opt => opt.Ignore())
                .ForMember(dest => dest.CourseEnrolls, opt => opt.Ignore());

            // ChangePasswordDto -> Student
            CreateMap<ChangePasswordDto, Student>()
                .ForMember(dest => dest.Password,      opt => opt.MapFrom(src => src.NewPassword))
                .ForMember(dest => dest.UpdationDate,  opt => opt.MapFrom(src =>
                    DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")))
                .ForMember(dest => dest.StudentRegno,  opt => opt.Ignore())
                .ForMember(dest => dest.StudentPhoto,  opt => opt.Ignore())
                .ForMember(dest => dest.StudentName,   opt => opt.Ignore())
                .ForMember(dest => dest.Pincode,       opt => opt.Ignore())
                .ForMember(dest => dest.Cgpa,          opt => opt.Ignore())
                .ForMember(dest => dest.Creationdate,  opt => opt.Ignore())
                .ForMember(dest => dest.CourseEnrolls, opt => opt.Ignore());

            // AdminResetPasswordDto -> Student
            CreateMap<AdminResetPasswordDto, Student>()
                .ForMember(dest => dest.Password,      opt => opt.MapFrom(src => src.NewPassword))
                .ForMember(dest => dest.UpdationDate,  opt => opt.MapFrom(src =>
                    DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")))
                .ForMember(dest => dest.StudentRegno,  opt => opt.Ignore())
                .ForMember(dest => dest.StudentPhoto,  opt => opt.Ignore())
                .ForMember(dest => dest.StudentName,   opt => opt.Ignore())
                .ForMember(dest => dest.Pincode,       opt => opt.Ignore())
                .ForMember(dest => dest.Cgpa,          opt => opt.Ignore())
                .ForMember(dest => dest.Creationdate,  opt => opt.Ignore())
                .ForMember(dest => dest.CourseEnrolls, opt => opt.Ignore());

            // UpdatePincodeDto -> Student
            CreateMap<UpdatePincodeDto, Student>()
                .ForMember(dest => dest.Pincode,       opt => opt.MapFrom(src => src.Pincode))
                .ForMember(dest => dest.UpdationDate,  opt => opt.MapFrom(src =>
                    DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")))
                .ForMember(dest => dest.StudentRegno,  opt => opt.Ignore())
                .ForMember(dest => dest.StudentPhoto,  opt => opt.Ignore())
                .ForMember(dest => dest.Password,      opt => opt.Ignore())
                .ForMember(dest => dest.StudentName,   opt => opt.Ignore())
                .ForMember(dest => dest.Cgpa,          opt => opt.Ignore())
                .ForMember(dest => dest.Creationdate,  opt => opt.Ignore())
                .ForMember(dest => dest.CourseEnrolls, opt => opt.Ignore());

            // ============================================================
            // UserLog Entity Mappings
            // ============================================================

            // UserLog -> UserLogDto
            // Entity uses: UserIp (byte[]) — DTO uses: UserIp (string)
            CreateMap<UserLog, UserLogDto>()
                .ForMember(dest => dest.Id,           opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.StudentRegno, opt => opt.MapFrom(src => src.StudentRegno))
                .ForMember(dest => dest.UserIp,       opt => opt.MapFrom(src =>
                    src.UserIp != null
                        ? System.Text.Encoding.UTF8.GetString(src.UserIp)
                        : string.Empty))
                .ForMember(dest => dest.LoginTime,    opt => opt.MapFrom(src => src.LoginTime ?? DateTime.MinValue))
                .ForMember(dest => dest.Logout,       opt => opt.MapFrom(src => src.Logout))
                .ForMember(dest => dest.Status,       opt => opt.MapFrom(src => src.Status ?? 0));

            // UserLog -> UserLogSummaryDto
            // IsActive is a computed property on the DTO, no mapping needed
            CreateMap<UserLog, UserLogSummaryDto>()
                .ForMember(dest => dest.Id,           opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.StudentRegno, opt => opt.MapFrom(src => src.StudentRegno))
                .ForMember(dest => dest.UserIp,       opt => opt.MapFrom(src =>
                    src.UserIp != null
                        ? System.Text.Encoding.UTF8.GetString(src.UserIp)
                        : string.Empty))
                .ForMember(dest => dest.LoginTime,    opt => opt.MapFrom(src => src.LoginTime ?? DateTime.MinValue))
                .ForMember(dest => dest.Logout,       opt => opt.MapFrom(src => src.Logout));

            // CreateUserLogDto -> UserLog
            // DTO uses: StudentRegno, UserIp (string), Status
            CreateMap<CreateUserLogDto, UserLog>()
                .ForMember(dest => dest.StudentRegno, opt => opt.MapFrom(src => src.StudentRegno))
                .ForMember(dest => dest.UserIp,       opt => opt.MapFrom(src =>
                    !string.IsNullOrEmpty(src.UserIp)
                        ? System.Text.Encoding.UTF8.GetBytes(src.UserIp)
                        : null))
                .ForMember(dest => dest.Status,       opt => opt.MapFrom(src => src.Status))
                .ForMember(dest => dest.LoginTime,    opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Id,           opt => opt.Ignore())
                .ForMember(dest => dest.Logout,       opt => opt.Ignore());
        }
    }
}