using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.LMS.Services.Models
{
    public class SubjectModel
    {
        public int SubjectId { get; set; }

        public required string SubjectCode { get; set; }

        public required string SubjectName { get; set; }

        public int Credit { get; set; }
    }
}
