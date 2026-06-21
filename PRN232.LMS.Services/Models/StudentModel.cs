using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.LMS.Services.Models
{
    public class StudentModel
    {
        public int StudentId { get; set; }

        public required string FullName { get; set; }

        public required string Email { get; set; }

        public DateTime DateOfBirth { get; set; }
    }
}
