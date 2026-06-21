using System.ComponentModel.DataAnnotations;

namespace PRN232.LMS.API.Requests
{
    public class UpdateSubjectRequest
    {
        [Required(ErrorMessage = "SubjectCode is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "SubjectCode must be between 2 and 50 characters")]
        public string SubjectCode { get; set; } = null!;

        [Required(ErrorMessage = "SubjectName is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "SubjectName must be between 2 and 100 characters")]
        public string SubjectName { get; set; } = null!;

        [Required(ErrorMessage = "Credit is required")]
        [Range(1, 10, ErrorMessage = "Credit must be between 1 and 10")]
        public int Credit { get; set; }
    }
}
