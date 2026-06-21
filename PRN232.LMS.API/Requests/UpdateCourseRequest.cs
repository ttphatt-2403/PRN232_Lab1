using System.ComponentModel.DataAnnotations;

namespace PRN232.LMS.API.Requests
{
    public class UpdateCourseRequest
    {
        [Required(ErrorMessage = "CourseName is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "CourseName must be between 2 and 100 characters")]
        public string CourseName { get; set; } = null!;

        public int? SemesterId { get; set; }
    }
}
