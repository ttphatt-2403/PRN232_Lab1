using PRN232.LMS.Repositories.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.LMS.Repositories.UnitOfWork
{
    public interface IUnitOfWork
    {
        IStudentRepository Students { get; }

        ICourseRepository Courses { get; }

        IEnrollmentRepository Enrollments { get; }

        ISubjectRepository Subjects { get; }

        ISemesterRepository Semesters { get; }

        IUserRepository Users { get; }

        IRefreshTokenRepository RefreshTokens { get; }

        IAuditLogRepository AuditLogs { get; }

        Task<int> SaveChangesAsync();
    }
}
