using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.LMS.Services.Models
{
    public class CourseModel
    {
        public int CourseId { get; set; }

        public required string CourseName { get; set; }

        public int? SemesterId { get; set; }
        public SemesterModel? Semester { get; set; }
        public int? EnrollmentCount { get; set; }
    }
}
