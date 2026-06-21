using System.ComponentModel.DataAnnotations;

namespace PRN232.LMS.API.Requests
{
    public class StudentQueryRequest
    {
        [StringLength(100)]
        public string? Search { get; set; }

        [RegularExpression("^(fullName|email|studentId)$", ErrorMessage = "SortBy must be fullName, email, or studentId")]
        public string? SortBy { get; set; }

        public bool Desc { get; set; }

        [Range(1, 1000)]
        public int Page { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 20;
    }
}
