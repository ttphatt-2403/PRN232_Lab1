using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.GenericRepository;

namespace PRN232.LMS.Repositories.Repositories
{
    public class SemesterRepository : GenericRepository<Semester>, ISemesterRepository
    {
        public SemesterRepository(LmsContext context)
            : base(context)
        {
        }
    }
}
