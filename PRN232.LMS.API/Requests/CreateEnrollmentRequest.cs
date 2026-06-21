using System.ComponentModel.DataAnnotations;

namespace PRN232.LMS.API.Requests
{
    public class CreateEnrollmentRequest
    {
        [Required]
        public int StudentId { get; set; }

        public string? Status { get; set; }
    }
}
