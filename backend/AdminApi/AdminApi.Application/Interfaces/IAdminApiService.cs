// using System.Threading.Tasks;
// using AdminApi.Application.DTOs.Admin;
// using AdminApi.Application.DTOs.Auth;

// namespace AdminApi.Application.Interfaces
// {
//     public interface IAdminApiService
//     {
//         Task<ChangePasswordResultDto> ChangePasswordAsync(ChangePasswordDto request);
//         Task<AdminLoginResultDto> LoginAsync(AdminLoginDto request);
//         Task<LogoutResultDto> LogoutAsync();
//     }
// }

using System.Collections.Generic;
using System.Threading.Tasks;
using AdminApi.Domain.Entities;
using AdminApi.Application.DTOs.Admin;
using AdminApi.Application.DTOs.Auth;
using AdminApi.Application.DTOs.Common;

namespace AdminApi.Application.Interfaces
{
    public interface IAdminApiService
    {
        // Auth
        Task<AdminLoginResultDto> LoginAsync(AdminLoginDto request);     // Use the one from Auth folder
        Task<LogoutResultDto> LogoutAsync();

        // Password
        Task<ChangePasswordResultDto> ChangePasswordAsync(ChangePasswordDto request);

        
    }
}