namespace PRN232.LMS.API.Responses
{
    public class StudentResponse
    {
        public int StudentId { get; set; }

        public string FullName { get; set; } = null!;

        public string Email { get; set; } = null!;

        public DateTime DateOfBirth { get; set; }

        public List<EnrollmentResponse>? Enrollments { get; set; }
    }

    public class EnrollmentResponse
    {
        public int EnrollmentId { get; set; }

        public int StudentId { get; set; }

        public int CourseId { get; set; }

        public DateTime EnrollDate { get; set; }

        public string Status { get; set; } = null!;

        public CourseResponse? Course { get; set; }
    }
}
