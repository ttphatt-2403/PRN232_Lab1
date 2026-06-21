using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.GenericRepository;

namespace PRN232.LMS.Repositories.Repositories
{
    public interface ICourseRepository : IGenericRepository<Course>
    {
        Task<Course?> GetCourseDetailAsync(int id);
    }
}
