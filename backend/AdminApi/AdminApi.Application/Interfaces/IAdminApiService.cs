using System.Threading.Tasks;
using AdminApi.Application.DTOs.Admin;
using AdminApi.Application.DTOs.Auth;

namespace AdminApi.Application.Interfaces
{
    public interface IAdminApiService
    {
        Task<ChangePasswordResultDto> ChangePasswordAsync(ChangePasswordDto request);
        Task<AdminLoginResultDto> LoginAsync(AdminLoginDto request);
        Task<LogoutResultDto> LogoutAsync();
    }
}