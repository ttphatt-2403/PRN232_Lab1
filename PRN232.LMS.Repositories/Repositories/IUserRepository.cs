using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.GenericRepository;

namespace PRN232.LMS.Repositories.Repositories
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByUsernameAsync(string username);
    }
}
