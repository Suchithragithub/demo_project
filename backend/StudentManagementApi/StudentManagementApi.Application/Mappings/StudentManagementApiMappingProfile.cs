using AutoMapper;
using StudentManagementApi.Application.DTOs.Student;
using StudentManagementApi.Application.DTOs.UserLog;
using StudentManagementApi.Application.DTOs.Common;
using StudentManagementApi.Domain.Entities;
using System;
using System.Linq;

namespace StudentManagementApi.Application.Mappings
{
    /// <summary>
    /// AutoMapper profile for StudentManagementApi microservice.
    /// Defines mappings between domain entities and DTOs for Student and UserLog entities.
    /// </summary>
    public class StudentManagementApiMappingProfile : Profile
    {
        public StudentManagementApiMappingProfile()
        {
            // ============================================================
            // Student Entity Mappings
            // ============================================================

            // Student -> StudentDetailDto
            CreateMap<Student, StudentDetailDto>()
                .ForMember(dest => dest.StudentRegno, opt => opt.MapFrom(src => src.StudentRegno))
                .ForMember(dest => dest.StudentPhoto, opt => opt.MapFrom(src => src.StudentPhoto))
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.StudentName))
                .ForMember(dest => dest.Session, opt => opt.MapFrom(src => src.Session))
                .ForMember(dest => dest.Department, opt => opt.MapFrom(src => src.Department))
                .ForMember(dest => dest.Semester, opt => opt.MapFrom(src => src.Semester))
                .ForMember(dest => dest.Cgpa, opt => opt.MapFrom(src => src.Cgpa))
                .ForMember(dest => dest.Creationdate, opt => opt.MapFrom(src => src.Creationdate))
                .ForMember(dest => dest.UpdationDate, opt => opt.MapFrom(src => src.UpdationDate));

            // Student -> StudentSummaryDto
            CreateMap<Student, StudentSummaryDto>()
                .ForMember(dest => dest.StudentRegno, opt => opt.MapFrom(src => src.StudentRegno))
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.StudentName))
                .ForMember(dest => dest.Department, opt => opt.MapFrom(src => src.Department))
                .ForMember(dest => dest.Session, opt => opt.MapFrom(src => src.Session))
                .ForMember(dest => dest.Semester, opt => opt.MapFrom(src => src.Semester))
                .ForMember(dest => dest.Cgpa, opt => opt.MapFrom(src => src.Cgpa));

            // Student -> StudentAuthResponseDto
            CreateMap<Student, StudentAuthResponseDto>()
                .ForMember(dest => dest.StudentRegno, opt => opt.MapFrom(src => src.StudentRegno))
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.StudentName))
                .ForMember(dest => dest.StudentPhoto, opt => opt.MapFrom(src => src.StudentPhoto))
                .ForMember(dest => dest.Department, opt => opt.MapFrom(src => src.Department))
                .ForMember(dest => dest.Session, opt => opt.MapFrom(src => src.Session))
                .ForMember(dest => dest.Semester, opt => opt.MapFrom(src => src.Semester))
                .ForMember(dest => dest.Token, opt => opt.Ignore())
                .ForMember(dest => dest.ExpiresAt, opt => opt.Ignore());

            // CreateStudentDto -> Student
            CreateMap<CreateStudentDto, Student>()
                .ForMember(dest => dest.StudentRegno, opt => opt.MapFrom(src => src.StudentRegno))
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.StudentName))
                .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password))
                .ForMember(dest => dest.StudentPhoto, opt => opt.MapFrom(src => src.StudentPhoto))
                .ForMember(dest => dest.Pincode, opt => opt.MapFrom(src => src.Pincode))
                .ForMember(dest => dest.Session, opt => opt.MapFrom(src => src.Session))
                .ForMember(dest => dest.Department, opt => opt.MapFrom(src => src.Department))
                .ForMember(dest => dest.Semester, opt => opt.MapFrom(src => src.Semester))
                .ForMember(dest => dest.Cgpa, opt => opt.MapFrom(src => src.Cgpa))
                .ForMember(dest => dest.Creationdate, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdationDate, opt => opt.Ignore())
                .ForMember(dest => dest.CourseEnrolls, opt => opt.Ignore());

            // UpdateStudentProfileDto -> Student
            CreateMap<UpdateStudentProfileDto, Student>()
                .ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.StudentName))
                .ForMember(dest => dest.StudentPhoto, opt => opt.MapFrom(src => src.StudentPhoto))
                .ForMember(dest => dest.Cgpa, opt => opt.MapFrom(src => src.Cgpa))
                .ForMember(dest => dest.Session, opt => opt.MapFrom(src => src.Session))
                .ForMember(dest => dest.Department, opt => opt.MapFrom(src => src.Department))
                .ForMember(dest => dest.Semester, opt => opt.MapFrom(src => src.Semester))
                .ForMember(dest => dest.UpdationDate, opt => opt.MapFrom(src => DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")))
                .ForMember(dest => dest.StudentRegno, opt => opt.Ignore())
                .ForMember(dest => dest.Password, opt => opt.Ignore())
                .ForMember(dest => dest.Pincode, opt => opt.Ignore())
                .ForMember(dest => dest.Creationdate, opt => opt.Ignore())
                .ForMember(dest => dest.CourseEnrolls, opt => opt.Ignore());

            // ChangePasswordDto -> Student (partial update)
            CreateMap<ChangePasswordDto, Student>()
                .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.NewPassword))
                .ForMember(dest => dest.UpdationDate, opt => opt.MapFrom(src => DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")))
                .ForMember(dest => dest.StudentRegno, opt => opt.Ignore())
                .ForMember(dest => dest.StudentPhoto, opt => opt.Ignore())
                .ForMember(dest => dest.StudentName, opt => opt.Ignore())
                .ForMember(dest => dest.Pincode, opt => opt.Ignore())
                .ForMember(dest => dest.Session, opt => opt.Ignore())
                .ForMember(dest => dest.Department, opt => opt.Ignore())
                .ForMember(dest => dest.Semester, opt => opt.Ignore())
                .ForMember(dest => dest.Cgpa, opt => opt.Ignore())
                .ForMember(dest => dest.Creationdate, opt => opt.Ignore())
                .ForMember(dest => dest.CourseEnrolls, opt => opt.Ignore());

            // AdminResetPasswordDto -> Student (partial update)
            CreateMap<AdminResetPasswordDto, Student>()
                .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.NewPassword))
                .ForMember(dest => dest.UpdationDate, opt => opt.MapFrom(src => DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")))
                .ForMember(dest => dest.StudentRegno, opt => opt.Ignore())
                .ForMember(dest => dest.StudentPhoto, opt => opt.Ignore())
                .ForMember(dest => dest.StudentName, opt => opt.Ignore())
                .ForMember(dest => dest.Pincode, opt => opt.Ignore())
                .ForMember(dest => dest.Session, opt => opt.Ignore())
                .ForMember(dest => dest.Department, opt => opt.Ignore())
                .ForMember(dest => dest.Semester, opt => opt.Ignore())
                .ForMember(dest => dest.Cgpa, opt => opt.Ignore())
                .ForMember(dest => dest.Creationdate, opt => opt.Ignore())
                .ForMember(dest => dest.CourseEnrolls, opt => opt.Ignore());

            // UpdatePincodeDto -> Student (partial update)
            CreateMap<UpdatePincodeDto, Student>()
                .ForMember(dest => dest.Pincode, opt => opt.MapFrom(src => src.NewPincode))
                .ForMember(dest => dest.UpdationDate, opt => opt.MapFrom(src => DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")))
                .ForMember(dest => dest.StudentRegno, opt => opt.Ignore())
                .ForMember(dest => dest.StudentPhoto, opt => opt.Ignore())
                .ForMember(dest => dest.Password, opt => opt.Ignore())
                .ForMember(dest => dest.StudentName, opt => opt.Ignore())
                .ForMember(dest => dest.Session, opt => opt.Ignore())
                .ForMember(dest => dest.Department, opt => opt.Ignore())
                .ForMember(dest => dest.Semester, opt => opt.Ignore())
                .ForMember(dest => dest.Cgpa, opt => opt.Ignore())
                .ForMember(dest => dest.Creationdate, opt => opt.Ignore())
                .ForMember(dest => dest.CourseEnrolls, opt => opt.Ignore());

            // ============================================================
            // UserLog Entity Mappings
            // ============================================================

            // UserLog -> UserLogDto
            CreateMap<UserLog, UserLogDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.StudentRegno, opt => opt.MapFrom(src => src.StudentRegno))
                .ForMember(dest => dest.Userip, opt => opt.MapFrom(src => src.Userip != null ? System.Text.Encoding.UTF8.GetString(src.Userip) : null))
                .ForMember(dest => dest.LoginTime, opt => opt.MapFrom(src => src.LoginTime))
                .ForMember(dest => dest.Logout, opt => opt.MapFrom(src => src.Logout))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status));

            // UserLog -> UserLogSummaryDto
            CreateMap<UserLog, UserLogSummaryDto>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.StudentRegno, opt => opt.MapFrom(src => src.StudentRegno))
                .ForMember(dest => dest.LoginTime, opt => opt.MapFrom(src => src.LoginTime))
                .ForMember(dest => dest.Logout, opt => opt.MapFrom(src => src.Logout))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status));

            // CreateUserLogDto -> UserLog
            CreateMap<CreateUserLogDto, UserLog>()
                .ForMember(dest => dest.StudentRegno, opt => opt.MapFrom(src => src.StudentRegno))
                .ForMember(dest => dest.Userip, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.Userip) ? System.Text.Encoding.UTF8.GetBytes(src.Userip) : null))
                .ForMember(dest => dest.LoginTime, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Logout, opt => opt.Ignore());
        }
    }
}
