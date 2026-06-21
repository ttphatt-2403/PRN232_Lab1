using System.ComponentModel.DataAnnotations;
using PRN232.LMS.API.Validation;

namespace PRN232.LMS.API.Requests
{
    public class CreateStudentRequest
    {
        [Required(ErrorMessage = "FullName is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "FullName must be between 2 and 100 characters")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [StringLength(100, ErrorMessage = "Email must not exceed 100 characters")]
        public string Email { get; set; } = null!;

        [Phone(ErrorMessage = "Phone number is invalid")]
        public string? Phone { get; set; }

        [Required(ErrorMessage = "DateOfBirth is required")]
        [DataType(DataType.Date)]
        [MinimumAge(16)]
        public DateTime DateOfBirth { get; set; }
    }
}
