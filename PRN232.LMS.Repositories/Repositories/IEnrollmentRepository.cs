using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.GenericRepository;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace PRN232.LMS.Repositories.Repositories
{
    public interface IEnrollmentRepository : IGenericRepository<Enrollment>
    {
        Task<List<Enrollment>> GetByCourseIdAsync(int courseId);
        Task<List<Enrollment>> GetByStudentIdAsync(int studentId);
    }
}
