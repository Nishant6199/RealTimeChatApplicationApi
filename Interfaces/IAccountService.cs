using RealTimeChatApplicationApi.DTOs;
using RealTimeChatApplicationApi.Models;
using RealTimeChatApplicationApi.Response;

namespace RealTimeChatApplicationApi.Interfaces
{
    public interface IAccountService
    {
        Task<GeneralResponse> RegisterUserAsync(RegisterDto dto);
        Task<LoginResponse> LoginUserAsync(LoginDto dto);

        Task<AppUser?> GetCurrentuserAsync();
    }
}
