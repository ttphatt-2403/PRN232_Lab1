namespace PRN232.LMS.API.Responses
{
    public class CourseResponse
    {
        public int CourseId { get; set; }

        public string CourseName { get; set; } = null!;

        public int? SemesterId { get; set; }

        public SemesterResponse? Semester { get; set; }
    }

    public class SemesterResponse
    {
        public int SemesterId { get; set; }

        public string SemesterName { get; set; } = null!;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }
    }
}
