using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.GenericRepository;

namespace PRN232.LMS.Repositories.Repositories
{
    public interface IRefreshTokenRepository : IGenericRepository<RefreshToken>
    {
        Task<RefreshToken?> GetActiveTokenAsync(string token);
    }
}
