using System.ComponentModel.DataAnnotations;

namespace PRN232.LMS.API.Requests
{
    public class LoginRequest
    {
        [Required]
        [StringLength(50)]
        [RegularExpression(@"^[A-Za-z0-9_.-]+$", ErrorMessage = "Username contains invalid characters")]
        public string Username { get; set; } = null!;

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = null!;
    }
}
