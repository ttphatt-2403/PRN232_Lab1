using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.GenericRepository;

namespace PRN232.LMS.Repositories.Repositories
{
    public class AuditLogRepository : GenericRepository<AuditLog>, IAuditLogRepository
    {
        public AuditLogRepository(LmsContext context) : base(context)
        {
        }
    }
}
