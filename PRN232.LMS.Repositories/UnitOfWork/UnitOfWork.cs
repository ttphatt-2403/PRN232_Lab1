using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.LMS.Repositories.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly LmsContext _context;

        public IStudentRepository Students { get; }

        public ICourseRepository Courses { get; }

        public IEnrollmentRepository Enrollments { get; }

        public ISubjectRepository Subjects { get; }

        public ISemesterRepository Semesters { get; }

        public IUserRepository Users { get; }

        public IRefreshTokenRepository RefreshTokens { get; }

        public IAuditLogRepository AuditLogs { get; }

        public UnitOfWork(LmsContext context)
        {
            _context = context;

            Students = new StudentRepository(context);
            Courses = new CourseRepository(context);
            Subjects = new SubjectRepository(context);
            Semesters = new SemesterRepository(context);
            Enrollments = new EnrollmentRepository(context);
            Users = new UserRepository(context);
            RefreshTokens = new RefreshTokenRepository(context);
            AuditLogs = new AuditLogRepository(context);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}

