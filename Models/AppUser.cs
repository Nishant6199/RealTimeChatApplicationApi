using Microsoft.AspNetCore.Identity;

namespace RealTimeChatApplicationApi.Models
{
    public class AppUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string? ProfileImage { get; set; }

    }
}
