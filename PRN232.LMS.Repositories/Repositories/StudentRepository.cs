using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.GenericRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.LMS.Repositories.Repositories
{
    public class StudentRepository :GenericRepository<Student>, IStudentRepository
    {
        public StudentRepository(LmsContext context)
       : base(context)
        {
        }

        public async Task<Student?> GetStudentDetailAsync(int id)
        {
            return await _dbSet
                .Include(x => x.Enrollments)
                .ThenInclude(x => x.Course)
                .FirstOrDefaultAsync(x => x.StudentId == id);
        }
    }
}
