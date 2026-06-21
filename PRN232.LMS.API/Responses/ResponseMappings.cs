using PRN232.LMS.Services.Models;

namespace PRN232.LMS.API.Responses
{
    public static class ResponseMappings
    {
        public static StudentResponse ToResponse(this StudentModel model)
        {
            return new StudentResponse
            {
                StudentId = model.StudentId,
                FullName = model.FullName,
                Email = model.Email,
                DateOfBirth = model.DateOfBirth
            };
        }

        public static CourseResponse ToResponse(this CourseModel model)
        {
            return new CourseResponse
            {
                CourseId = model.CourseId,
                CourseName = model.CourseName,
                SemesterId = model.SemesterId,
                Semester = model.Semester?.ToResponse()
            };
        }

        public static SemesterResponse ToResponse(this SemesterModel model)
        {
            return new SemesterResponse
            {
                SemesterId = model.SemesterId,
                SemesterName = model.SemesterName,
                StartDate = model.StartDate,
                EndDate = model.EndDate
            };
        }

        public static SubjectResponse ToResponse(this SubjectModel model)
        {
            return new SubjectResponse
            {
                SubjectId = model.SubjectId,
                SubjectCode = model.SubjectCode,
                SubjectName = model.SubjectName,
                Credit = model.Credit
            };
        }

        public static EnrollmentResponse ToResponse(this EnrollmentModel model)
        {
            return new EnrollmentResponse
            {
                EnrollmentId = model.EnrollmentId,
                StudentId = model.StudentId,
                CourseId = model.CourseId,
                EnrollDate = model.EnrollDate,
                Status = model.Status
            };
        }
    }
}
