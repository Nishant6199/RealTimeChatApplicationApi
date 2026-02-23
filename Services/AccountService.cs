using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RealTimeChatApplicationApi.DTOs;
using RealTimeChatApplicationApi.Extensions;
using RealTimeChatApplicationApi.Interfaces;
using RealTimeChatApplicationApi.Models;
using RealTimeChatApplicationApi.Response;

namespace RealTimeChatApplicationApi.Services
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly TokenService _tokenServ;
        public AccountService(UserManager<AppUser> userManager, IHttpContextAccessor httpContextAccessor, TokenService tokenser)
        {
            _userManager = userManager;
            _contextAccessor = httpContextAccessor;
            _tokenServ = tokenser;
        }

        public async Task<LoginResponse> LoginUserAsync(LoginDto dto)
        {
            if (dto is null)
            {
                return new LoginResponse(false, "Invalid user details");
            }

            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user is null)
            {
                return new LoginResponse(false, "User not found");
            }

            var result = await _userManager.CheckPasswordAsync(user, dto.Password);

            if (!result)
            {
                return new LoginResponse(false, "Invalid email/password");
            }

            var token = _tokenServ.GenerateToken(user.Id, user.UserName!);

            return new LoginResponse(true, "Login Successfully", token);
        }

        public async Task<GeneralResponse> RegisterUserAsync(RegisterDto dto)
        {
            var userExists = await _userManager.FindByEmailAsync(dto.Email!);

            if (userExists != null)
            {
                return new GeneralResponse(false, "User Already Exists");
            }

            var userName = await _userManager.FindByNameAsync(dto.UserName!);

            if (userName != null)
            {
                return new GeneralResponse(false, "UserName Already Exists");
            }

            if (dto.ProfileImage is null)
            {
                return new GeneralResponse(false, "Profile Image is not uploaded");
            }

            var picture = await FileUpload.Upload(dto.ProfileImage);
            var request = _contextAccessor.HttpContext!.Request;
            picture = $"{request.Scheme}://{request.Host}/uploads/{picture}";

            var user = new AppUser
            {
                FullName = dto.FullName,
                UserName = dto.UserName,
                Email = dto.Email,
                ProfileImage = picture
            };

            var result = await _userManager.CreateAsync(user, dto.Password!);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return new GeneralResponse(false, $"User Creation Failed: {errors}");
            }

            return new GeneralResponse(true, "User Register Successfully");
        }

        public async Task<AppUser?> GetCurrentuserAsync()
        {
            var currentLoggedInUserId = _contextAccessor.HttpContext?.User.GetUserId();

            if (string.IsNullOrEmpty(currentLoggedInUserId.ToString()))
            {
                return null;
            }

            var currentLoggedInUser = await _userManager.Users
                .SingleOrDefaultAsync(x => x.Id == currentLoggedInUserId.ToString());

            return currentLoggedInUser!;
        }
    }
}
