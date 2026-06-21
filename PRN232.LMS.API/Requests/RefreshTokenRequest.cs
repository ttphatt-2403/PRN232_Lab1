using System.ComponentModel.DataAnnotations;

namespace PRN232.LMS.API.Requests
{
    public class RefreshTokenRequest
    {
        [Required]
        [StringLength(500)]
        public string RefreshToken { get; set; } = null!;
    }
}
