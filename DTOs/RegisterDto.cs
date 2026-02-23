using System.ComponentModel.DataAnnotations;

namespace RealTimeChatApplicationApi.DTOs
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "FullName is required")]
        [MinLength(5)]
        [MaxLength(100)]
        public string? FullName { get; set; }

        [Required(ErrorMessage = "UserName is required")]
        public string? UserName { get; set; }

        [DataType(DataType.EmailAddress)]
        [EmailAddress]
        [Required(ErrorMessage = "Email is required")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Profile Image is required")]
        public IFormFile? ProfileImage { get; set; }

        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Password is required")]
        public string? Password { get; set; }

        
    }
}
