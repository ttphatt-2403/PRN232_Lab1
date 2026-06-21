using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.GenericRepository;

namespace PRN232.LMS.Repositories.Repositories
{
    public class CourseRepository : GenericRepository<Course>, ICourseRepository
    {
        public CourseRepository(LmsContext context)
            : base(context)
        {
        }

        public async Task<Course?> GetCourseDetailAsync(int id)
        {
            return await _dbSet
                .Include(x => x.Semester)
                .Include(x => x.Enrollments)
                .FirstOrDefaultAsync(x => x.CourseId == id);
        }
    }
}
