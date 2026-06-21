using System.ComponentModel.DataAnnotations;

namespace PRN232.LMS.API.Requests
{
    public class CreateSemesterRequest
    {
        [Required(ErrorMessage = "SemesterName is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "SemesterName must be between 2 and 100 characters")]
        public string SemesterName { get; set; } = null!;

        [Required(ErrorMessage = "StartDate is required")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "EndDate is required")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }
    }
}
